using EventoWeb.Comum.Negocio.ObjetosValor;

namespace EventoWeb.Comum.Negocio.Entidades.Notificacoes
{
    public class ModeloMensagemEmail : ModeloMensagemNotificacao
    {
        private StringClob m_Mensagem;
        private String200 m_Assunto;

        public ModeloMensagemEmail(Evento evento, EnumTipoNotificacao tipo, String200 nome, String200 assunto, StringClob mensagem)
            : base(evento, EnumMeioNotificacao.EMail, tipo, nome)
        {
            Assunto = assunto ?? throw new ArgumentNullException(nameof(assunto));
            Mensagem = mensagem ?? throw new ArgumentNullException(nameof(mensagem));
        }

        protected ModeloMensagemEmail() { }

        public virtual StringClob Mensagem
        {
            get => m_Mensagem;
            protected set => m_Mensagem = value;
        }

        public virtual String200 Assunto
        {
            get => m_Assunto;
            protected set => m_Assunto = value;
        }

        public virtual void IncluirAnexo(AnexoModeloMensagem anexo)
        {
            ArgumentNullException.ThrowIfNull(anexo);
            m_Anexos.Add(anexo);
        }

        public virtual void RemoverAnexo(AnexoModeloMensagem anexo)
        {
            m_Anexos.Remove(anexo);
        }

        public override string ObterDestinatario(Pessoa pessoa) => pessoa.Email.Endereco;
    }
}
