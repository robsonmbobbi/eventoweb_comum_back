using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Comum.Negocio.ObjetosValor;
using static EventoWeb.Comum.Testes.Negocio.Fixtures.ArquivosFixtures;
using static EventoWeb.Comum.Testes.Negocio.Fixtures.EventosFixtures;

namespace EventoWeb.Comum.Testes.Negocio.Fixtures
{
    /// <summary>
    /// Fixtures para criação de dados de teste reutilizáveis relacionados a Notificações
    /// </summary>
    public static class NotificacoesFixtures
    {
        /// <summary>
        /// Cria um ModeloMensagemEmail com dados válidos
        /// </summary>
        public static ModeloMensagemEmail CriarModeloEmailValido(
            EnumTipoNotificacao tipo = EnumTipoNotificacao.InscricaoRecebidaAdulto,
            Evento? evento = null)
        {
            return new ModeloMensagemEmail(
                evento ?? CriarEventoValido(),
                tipo,
                new String200("Modelo de Teste"),
                new String200("Assunto de Teste"),
                new StringClob("Esta é uma mensagem de teste para notificação")
            );
        }

        /// <summary>
        /// Cria um ModeloMensagemWhatsapp com dados válidos
        /// </summary>
        public static ModeloMensagemWhatsapp CriarModeloWhatsappValido(
            EnumTipoNotificacao tipo = EnumTipoNotificacao.InscricaoRecebidaAdulto,
            Evento? evento = null)
        {
            return new ModeloMensagemWhatsapp(
                evento ?? CriarEventoValido(),
                tipo,
                new String200("Modelo WhatsApp de Teste"),
                new String200("inscricao_recebida")
            );
        }

        /// <summary>
        /// Cria um ModeloMensagemNotificacao (e-mail) com dados válidos
        /// </summary>
        public static ModeloMensagemNotificacao CriarModeloMensagemValido() => CriarModeloEmailValido();

        /// <summary>
        /// Cria um ModeloMensagemNotificacao (e-mail) com tipo específico
        /// </summary>
        public static ModeloMensagemNotificacao CriarModeloMensagemComTipo(EnumTipoNotificacao tipo) => CriarModeloEmailValido(tipo);

        /// <summary>
        /// Cria um anexo de modelo com um PDF
        /// </summary>
        public static AnexoModeloMensagem CriarAnexoValido(string nomeArquivo = "Regulamento.pdf")
        {
            return new AnexoModeloMensagem(new String200(nomeArquivo), CriarPDF());
        }

        /// <summary>
        /// Cria uma MensagemNotificacao com dados válidos
        /// </summary>
        public static MensagemNotificacao CriarMensagemNotificacaoValida()
        {
            var modelo = CriarModeloMensagemValido();
            var destinatario = new String500("contato@exemplo.com");
            var variaveisJson = new StringClob("{\"nome\": \"João\", \"evento\": \"Congresso 2024\"}");

            return new MensagemNotificacao(modelo, destinatario, variaveisJson);
        }

        /// <summary>
        /// Cria uma MensagemNotificacao sem variáveis JSON
        /// </summary>
        public static MensagemNotificacao CriarMensagemNotificacaoSemVariaveis()
        {
            var modelo = CriarModeloMensagemValido();
            var destinatario = new String500("contato@exemplo.com");

            return new MensagemNotificacao(modelo, destinatario, null);
        }

        /// <summary>
        /// Cria uma MensagemNotificacao com destinatário específico
        /// </summary>
        public static MensagemNotificacao CriarMensagemNotificacaoComDestinatario(string destinatario)
        {
            var modelo = CriarModeloMensagemValido();
            var variaveisJson = new StringClob("{\"nome\": \"Teste\"}");

            return new MensagemNotificacao(modelo, new String500(destinatario), variaveisJson);
        }

        /// <summary>
        /// Cria uma MensagemNotificacao com variáveis JSON específicas
        /// </summary>
        public static MensagemNotificacao CriarMensagemNotificacaoComVariaveis(string variaveisJson)
        {
            var modelo = CriarModeloMensagemValido();
            var destinatario = new String500("contato@exemplo.com");

            return new MensagemNotificacao(
                modelo,
                destinatario,
                string.IsNullOrEmpty(variaveisJson) ? null : new StringClob(variaveisJson)
            );
        }
    }
}
