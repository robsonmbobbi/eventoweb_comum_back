using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Comum.Negocio.Servicos.Notificacoes;
using System.Text.Json;

namespace EventoWeb.Comum.Negocio.Servicos.Notificacoes.Pedidos
{
    public class SrvNotificacaoPedidoRealizado(IModelosMensagemNotificacao modelosNotificacao, IPersistencia<MensagemNotificacao> mensagens, IEnvioNotificacao envioNotificacao)
    {
        private const string SemFormaPagamento = "Nenhum";

        private readonly IModelosMensagemNotificacao m_ModelosNotificacao = modelosNotificacao;
        private readonly IPersistencia<MensagemNotificacao> m_Mensagens = mensagens;
        private readonly IEnvioNotificacao m_EnvioNotificacao = envioNotificacao;

        public void Notificar(Pedido pedido)
        {
            var modelos = m_ModelosNotificacao.ListarPorTipo(pedido.Evento.Id, EnumTipoNotificacao.PedidoRealizado);
            foreach (var modelo in modelos)
            {
                var variaveis = modelo is ModeloMensagemWhatsapp
                    ? GerarVariaveisWhatsapp(pedido)
                    : GerarVariaveisEmail(pedido);

                var mensagem = new MensagemNotificacao(
                    modelo,
                    new String500(modelo.ObterDestinatario(pedido.Pagador)),
                    new StringClob(variaveis)
                );
                m_Mensagens.Incluir(mensagem);
                m_EnvioNotificacao.EnviarERegistrar(m_Mensagens, mensagem);
            }
        }

        // Só débito tem forma de pagamento; desconto e isenção são solicitações.
        private static string ObterFormaPagamento(Pedido pedido)
        {
            return pedido.Tipo == EnumTipoPedido.Debito && pedido.FormaPagamento != null
                ? FormatacaoVariaveis.Texto(pedido.FormaPagamento.Nome.Valor, SemFormaPagamento)
                : SemFormaPagamento;
        }

        private static string GerarVariaveisEmail(Pedido pedido)
        {
            var formaPagamento = ObterFormaPagamento(pedido);

            return JsonSerializer.Serialize(
                new
                {
                    NomeEvento = pedido.Evento.Nome.Valor,
                    pedido.Valor.Valor,
                    TipoPedido = FormatacaoVariaveis.TipoPedido(pedido.Tipo),
                    FormaPagamento = formaPagamento,
                    // Mantida para os templates de e-mail já cadastrados.
                    TipoTransacao = formaPagamento,
                    ContatoSecretaria = pedido.Evento.ContatoSecretaria?.Valor
                }
            );
        }

        private static string GerarVariaveisWhatsapp(Pedido pedido)
        {
            return FormatacaoVariaveis.Serializar(new Dictionary<string, string>
            {
                ["evento"] = FormatacaoVariaveis.Texto(pedido.Evento.Nome.Valor),
                ["valor"] = FormatacaoVariaveis.Valor(pedido.Valor.Valor),
                ["tipo_pedido"] = FormatacaoVariaveis.TipoPedido(pedido.Tipo),
                ["forma_pagamento"] = ObterFormaPagamento(pedido),
                ["contato_secretaria"] = FormatacaoVariaveis.Texto(pedido.Evento.ContatoSecretaria?.Valor)
            });
        }
    }
}
