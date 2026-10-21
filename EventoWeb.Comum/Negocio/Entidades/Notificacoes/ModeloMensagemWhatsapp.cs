using EventoWeb.Comum.Negocio.ObjetosValor;

namespace EventoWeb.Comum.Negocio.Entidades.Notificacoes
{
    /// <summary>
    /// Modelo que referencia um template aprovado na Meta. O texto vive no template;
    /// aqui ficam só o nome, o idioma e, no máximo, um anexo (cabeçalho de mídia).
    /// </summary>
    public class ModeloMensagemWhatsapp : ModeloMensagemNotificacao
    {
        public const string IdiomaPadrao = "pt_BR";

        private String200 m_NomeTemplate;
        private String100 m_IdiomaTemplate;

        public ModeloMensagemWhatsapp(Evento evento, EnumTipoNotificacao tipo, String200 nome, String200 nomeTemplate, String100? idiomaTemplate = null)
            : base(evento, EnumMeioNotificacao.WhatsApp, tipo, nome)
        {
            NomeTemplate = nomeTemplate ?? throw new ArgumentNullException(nameof(nomeTemplate));
            IdiomaTemplate = idiomaTemplate ?? new String100(IdiomaPadrao);
        }

        protected ModeloMensagemWhatsapp() { }

        public virtual String200 NomeTemplate
        {
            get => m_NomeTemplate;
            protected set => m_NomeTemplate = value;
        }

        public virtual String100 IdiomaTemplate
        {
            get => m_IdiomaTemplate;
            protected set => m_IdiomaTemplate = value;
        }

        public virtual AnexoModeloMensagem? Anexo => m_Anexos.FirstOrDefault();

        public virtual void DefinirAnexo(AnexoModeloMensagem? anexo)
        {
            m_Anexos.Clear();
            if (anexo != null)
                m_Anexos.Add(anexo);
        }

        public override string ObterDestinatario(Pessoa pessoa) => pessoa.CelularWP.Numero;
    }
}
