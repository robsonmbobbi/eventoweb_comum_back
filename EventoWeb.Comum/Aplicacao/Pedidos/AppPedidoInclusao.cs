using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Comum.Negocio.Servicos;
using EventoWeb.Comum.Negocio.Servicos.Notificacoes;
using EventoWeb.Comum.Negocio.Servicos.Notificacoes.Inscricoes;
using EventoWeb.Comum.Negocio.Servicos.Notificacoes.Pedidos;

namespace EventoWeb.Comum.Aplicacao.Pedidos;

public class AppPedidoInclusao : AppBase
{
    private readonly IInscricoes m_Inscricoes;
    private readonly IPedidos m_Pedidos;
    private readonly IPessoas m_Pessoas;
    private readonly IEventos m_Eventos;
    private readonly IFormasPagamento m_FormasPagamento;
    private readonly IIntegracaoFinanceiraPorFormasPagamentos m_Integracoes;
    private readonly IDictionary<EnumIntegracaoExterna, IIntegracaoExterna> m_IntegracoesExternas;
    private readonly IRegistrosIntegracoesFinanceiras m_RegistrosIntegracao;
    private readonly IModelosMensagemNotificacao m_ModelosNotificacao;
    private readonly IMensagens m_Mensagens;
    private readonly IEnvioNotificacao m_EnvioNotificacao;

    public AppPedidoInclusao(
        IContexto contexto,
        IInscricoes inscricoes,
        IPedidos pedidos,
        IEventos eventos,
        IFormasPagamento formasPagamento,
        IPessoas pessoas,
        IDictionary<EnumIntegracaoExterna, IIntegracaoExterna> integracoesExternas,
        IIntegracaoFinanceiraPorFormasPagamentos integracoes,
        IRegistrosIntegracoesFinanceiras registrosIntegracao,
        IModelosMensagemNotificacao modelosNotificacao,
        IMensagens mensagens,
        IEnvioNotificacao envioNotificacao) : base(contexto)
    {
        m_Inscricoes = inscricoes;
        m_Pedidos = pedidos;
        m_Eventos = eventos;
        m_Pessoas = pessoas;
        m_FormasPagamento = formasPagamento;
        m_IntegracoesExternas = integracoesExternas;
        m_Integracoes = integracoes;
        m_RegistrosIntegracao = registrosIntegracao;
        m_ModelosNotificacao = modelosNotificacao;
        m_Mensagens = mensagens;
        m_EnvioNotificacao = envioNotificacao;
    }

    /// <param name="dtoPedido">Dados do pedido.</param>
    /// <param name="ipRemoto">IP do pagador, exigido no pagamento com os dados do cartão.</param>
    /// <param name="permitirLinkPagamento">
    /// Gera pedidos no cartão sem os dados do cartão, retornando o link de pagamento do integrador.
    /// Fica fora do DTO para que só a aplicação hospedeira possa habilitar.
    /// </param>
    public DTOResultadoPedido Incluir(DTOPedidoInclusao dtoPedido, string? ipRemoto, bool permitirLinkPagamento = false)
    {
        DTOResultadoPedido? resultado = null;
        ExecutarSeguramente(() =>
        {
            var evento = m_Eventos.Obter(dtoPedido.IdEvento) ??
                throw new Exception($"Evento não encontrado com o id {dtoPedido.IdEvento}");

            var pessoa = GerenciarPessoa(dtoPedido);
            FormaPagamento? forma = null;

            if (dtoPedido.Tipo == EnumTipoPedido.Debito)
            {
                forma = dtoPedido.IdFormaPagamento.HasValue
                    ? m_FormasPagamento.Obter(dtoPedido.IdFormaPagamento.Value)
                    : throw new Exception("Forma de pagamento deve ser informada para pedidos do tipo débito.");
            }

            DadosCartaoCredito? dadosCartao = null;
            if (forma?.Tipo == EnumTipoPagamento.CartaoCredito && !permitirLinkPagamento)
            {
                dadosCartao = ConverterDadosCartao(
                    dtoPedido.DadosCartao ?? throw new Exception("Dados do cartão de crédito devem ser informados para pagamento com cartão."),
                    ipRemoto ?? throw new Exception("Não foi possível identificar o IP do pagador."));
            }
            
            var inscricoes = dtoPedido.IdsInscricoes.Select(id =>
                    m_Inscricoes.Obter(id) ?? throw new Exception($"Inscrição não encontrada com o id {id}"))
                .ToList();

            var pedido = new Pedido(
                evento,
                pessoa,
                inscricoes,
                new ValorMonetario(dtoPedido.Valor),
                dtoPedido.Tipo,
                forma,
                dtoPedido.Motivo == null ? null : new StringClob(dtoPedido.Motivo)
            );

            var servicoPedido = new SrvInclusaoPedido(
                m_Inscricoes, 
                m_Pedidos,
                m_IntegracoesExternas,
                m_Integracoes,
                m_RegistrosIntegracao,
                new SrvNotificacaoInscricao(m_ModelosNotificacao, m_Mensagens, m_EnvioNotificacao),
                new SrvNotificacaoPedidoRealizado(m_ModelosNotificacao, m_Mensagens, m_EnvioNotificacao)
            );
            var resultadoIntegracao = servicoPedido.Incluir(pedido, dtoPedido.NumeroParcelas, dadosCartao);

            resultado = new DTOResultadoPedido
            {
                IdPedido = pedido.Id,
                IdEvento = pedido.Evento.Id,
                Valor = pedido.Valor.Valor,
                Tipo = pedido.Tipo,
                IdFormaPagamento = pedido.FormaPagamento?.Id
            };

            if (resultadoIntegracao != null)
            {
                resultado.Debito = new DTODebitoPedido
                {
                    TipoTransacao = resultadoIntegracao.TipoTransacao,
                    Status = resultadoIntegracao.Status,
                    ImagemQRCodePixBase64 = resultadoIntegracao.ImagemQRCodePixBase64,
                    PixCopiaECola = resultadoIntegracao.PixCopiaECola,
                    LinkPagamento = resultadoIntegracao.LinkPagamento
                };
            }
        });

        return resultado!;
    }

    private static DadosCartaoCredito ConverterDadosCartao(DTODadosCartaoPedido dto, string ipRemoto)
    {
        var ano = SomenteDigitos(dto.AnoExpiracao);
        if (ano.Length == 2)
            ano = "20" + ano;

        return new DadosCartaoCredito
        {
            NumeroCartao = SomenteDigitos(dto.NumeroCartao),
            NomeImpressoCartao = dto.NomeImpressoCartao?.Trim() ?? "",
            MesExpiracao = SomenteDigitos(dto.MesExpiracao).PadLeft(2, '0'),
            AnoExpiracao = ano,
            CodigoSeguranca = SomenteDigitos(dto.CodigoSeguranca),
            NomeTitular = dto.NomeTitular?.Trim() ?? "",
            EmailTitular = dto.EmailTitular?.Trim() ?? "",
            CpfOuCnpjTitular = SomenteAlfanumericos(dto.CpfOuCnpjTitular),
            CepTitular = SomenteDigitos(dto.CepTitular),
            NumeroEnderecoTitular = dto.NumeroEnderecoTitular?.Trim() ?? "",
            ComplementoEnderecoTitular = string.IsNullOrWhiteSpace(dto.ComplementoEnderecoTitular) ? null : dto.ComplementoEnderecoTitular.Trim(),
            TelefoneTitular = SomenteDigitos(dto.TelefoneTitular),
            IpRemoto = ipRemoto
        };
    }

    private static string SomenteDigitos(string? valor) =>
        new string((valor ?? "").Where(char.IsDigit).ToArray());

    /// <summary>Mantém letras e dígitos ASCII em maiúsculas (CPF ou CNPJ, inclusive o CNPJ alfanumérico).</summary>
    private static string SomenteAlfanumericos(string? valor) =>
        new string((valor ?? "").Where(char.IsAsciiLetterOrDigit).Select(char.ToUpperInvariant).ToArray());
    
    private Pessoa GerenciarPessoa(DTOPedidoInclusao dtoPedido)
    {
        var ehInclusao = false;
        var pessoa = m_Pessoas.ObterPorCPF(dtoPedido.CPFPagador);
        if (pessoa == null)
        {
            ehInclusao = true;
            
            pessoa = new Pessoa(
                new CPF(dtoPedido.CPFPagador),
                new String200(dtoPedido.NomePagador),
                new EMail(dtoPedido.EmailPagador),
                new Telefone(dtoPedido.CelularPagador)
            );
        }
        else
        {
            pessoa.Nome = new String200(dtoPedido.NomePagador);
            pessoa.Email = new EMail(dtoPedido.EmailPagador);
            pessoa.CelularWP = new Telefone(dtoPedido.CelularPagador);
        }

        if (ehInclusao)
        {
            m_Pessoas.Incluir(pessoa);
        }
        else
        {
            m_Pessoas.Atualizar(pessoa);
        }

        return pessoa;
    }
}
