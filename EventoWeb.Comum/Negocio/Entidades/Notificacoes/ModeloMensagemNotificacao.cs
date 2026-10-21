using EventoWeb.Comum.Negocio.ObjetosValor;

namespace EventoWeb.Comum.Negocio.Entidades.Notificacoes
{
    public abstract class ModeloMensagemNotificacao : Entidade
    {
        protected IList<AnexoModeloMensagem> m_Anexos = new List<AnexoModeloMensagem>();

        protected ModeloMensagemNotificacao(Evento evento, EnumMeioNotificacao meio, EnumTipoNotificacao tipo, String200 nome)
        {
            Evento = evento ?? throw new ArgumentNullException(nameof(evento));
            Meio = meio;
            Tipo = tipo;
            Nome = nome ?? throw new ArgumentNullException(nameof(nome));
            Ativo = true;
        }

        protected ModeloMensagemNotificacao() { }

        public virtual Evento Evento { get; protected set; }
        public virtual EnumMeioNotificacao Meio { get; protected set; }
        public virtual EnumTipoNotificacao Tipo { get; protected set; }
        public virtual String200 Nome { get; protected set; }
        public virtual bool Ativo { get; set; }

        public virtual IEnumerable<AnexoModeloMensagem> Anexos => m_Anexos;

        public abstract string ObterDestinatario(Pessoa pessoa);
    }
}
