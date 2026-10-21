using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Comum.Negocio.Servicos.Notificacoes;
using System.Text.Json;

namespace EventoWeb.Comum.Negocio.Servicos.Notificacoes.Inscricoes
{
    public enum EnumTipoNotificacaoInscricao { InscricaoRecebida, InscricaoAceita, InscricaoRejeitada }

    public class SrvNotificacaoInscricao(IModelosMensagemNotificacao modelosNotificacao, IMensagens mensagens, IEnvioNotificacao envioNotificacao)
    {
        private readonly IModelosMensagemNotificacao m_ModelosNotificacao = modelosNotificacao;
        private readonly IMensagens m_Mensagens = mensagens;
        private readonly IEnvioNotificacao m_EnvioNotificacao = envioNotificacao;

        public void Notificar(IEnumerable<Inscricao> inscricoes, EnumTipoNotificacaoInscricao tipo)
        {
            foreach(var inscricao in inscricoes)
            {
                var modelos = m_ModelosNotificacao.ListarPorTipo(inscricao.Evento.Id, ObterTipoNotificacao(inscricao, tipo));
                foreach(var modelo in modelos)
                {
                    var variaveis = modelo is ModeloMensagemWhatsapp
                        ? GerarVariaveisWhatsapp(inscricao)
                        : GerarVariaveisEmail(inscricao);

                    var mensagem = new MensagemNotificacao(modelo, new String500(modelo.ObterDestinatario(inscricao.Pessoa)), new StringClob(variaveis));
                    m_Mensagens.Incluir(mensagem);
                    m_EnvioNotificacao.EnviarERegistrar(m_Mensagens, mensagem);
                }
            }
        }

        private static EnumTipoNotificacao ObterTipoNotificacao(Inscricao inscricao, EnumTipoNotificacaoInscricao tipo)
        {
            return tipo switch
            {
                EnumTipoNotificacaoInscricao.InscricaoRecebida => inscricao is InscricaoInfantil
                    ? EnumTipoNotificacao.InscricaoRecebidaInfantil
                    : EnumTipoNotificacao.InscricaoRecebidaAdulto,
                EnumTipoNotificacaoInscricao.InscricaoAceita => EnumTipoNotificacao.InscricaoAceita,
                EnumTipoNotificacaoInscricao.InscricaoRejeitada => EnumTipoNotificacao.InscricaoRejeitada,
                _ => throw new ArgumentOutOfRangeException(nameof(tipo), tipo, null)
            };
        }

        private string GerarVariaveisEmail(Inscricao inscricao)
        {
            var infantil = inscricao as InscricaoInfantil;

            return JsonSerializer.Serialize(
                new
                {
                    Tipo = inscricao is InscricaoInfantil ? "Infantil" : "Participante",
                    inscricao.Pessoa.Nome.Valor,
                    CPF = inscricao.Pessoa.CPF.Numero,
                    Email = inscricao.Pessoa.Email.Endereco,
                    Celular = inscricao.Pessoa.CelularWP.Numero,
                    inscricao.Pessoa.EhVegetariano,
                    inscricao.Pessoa.EhDiabetico,
                    inscricao.Pessoa.AlergiaAlimentos,
                    inscricao.Pessoa.UsaAdocanteDiariamente,
                    Evento = inscricao.Evento.Nome.Valor,
                    NomeCracha = inscricao.NomeCracha?.Valor,
                    inscricao.DormeEvento,
                    Observacoes = inscricao.Observacoes?.Valor,
                    Responsavel1 = infantil?.InscricaoResponsavel1.Pessoa.Nome.Valor,
                    Responsavel2 = infantil?.InscricaoResponsavel2?.Pessoa.Nome.Valor,
                    ContatoSecretaria = inscricao.Evento.ContatoSecretaria?.Valor
                }
            );
        }

        private string GerarVariaveisWhatsapp(Inscricao inscricao)
        {
            var pessoa = inscricao.Pessoa;
            var variaveis = new Dictionary<string, string>
            {
                ["primeiro_nome"] = FormatacaoVariaveis.PrimeiroNome(pessoa.Nome.Valor),
                ["evento"] = FormatacaoVariaveis.Texto(inscricao.Evento.Nome.Valor),
                ["tipo"] = FormatacaoVariaveis.TipoInscricao(inscricao),
                ["nome_cracha"] = FormatacaoVariaveis.Texto(inscricao.NomeCracha?.Valor),
                ["dorme_evento"] = FormatacaoVariaveis.SimNao(inscricao.DormeEvento),
                ["observacoes"] = FormatacaoVariaveis.Texto(inscricao.Observacoes?.Valor, FormatacaoVariaveis.Nenhuma),
                ["nome_completo"] = FormatacaoVariaveis.Texto(pessoa.Nome.Valor),
                ["cpf"] = FormatacaoVariaveis.CpfMascarado(pessoa.CPF.Numero),
                ["email"] = FormatacaoVariaveis.Texto(pessoa.Email.Endereco),
                ["celular"] = FormatacaoVariaveis.Celular(pessoa.CelularWP.Numero),
                ["alergia_alimentos"] = FormatacaoVariaveis.Texto(pessoa.AlergiaAlimentos?.Valor, FormatacaoVariaveis.Nenhuma),
                ["diabetico"] = FormatacaoVariaveis.SimNao(pessoa.EhDiabetico),
                ["vegetariano"] = FormatacaoVariaveis.SimNao(pessoa.EhVegetariano),
                ["usa_adocante"] = FormatacaoVariaveis.SimNao(pessoa.UsaAdocanteDiariamente),
                ["contato_secretaria"] = FormatacaoVariaveis.Texto(inscricao.Evento.ContatoSecretaria?.Valor)
            };

            if (inscricao is InscricaoInfantil infantil)
            {
                variaveis["responsaveis"] = FormatacaoVariaveis.Responsaveis(
                    infantil.InscricaoResponsavel1.Pessoa.Nome.Valor,
                    infantil.InscricaoResponsavel2?.Pessoa.Nome.Valor);
            }

            return FormatacaoVariaveis.Serializar(variaveis);
        }
    }
}
