using EventoWeb.Comum.Negocio.ObjetosValor;

namespace EventoWeb.Comum.Negocio.Entidades.Notificacoes
{
    public class AnexoModeloMensagem : Entidade
    {
        public AnexoModeloMensagem(String200 nomeArquivo, ArquivoBinario arquivo)
        {
            NomeArquivo = nomeArquivo ?? throw new ArgumentNullException(nameof(nomeArquivo));
            Arquivo = arquivo ?? throw new ArgumentNullException(nameof(arquivo));
        }

        protected AnexoModeloMensagem() { }

        public virtual String200 NomeArquivo { get; protected set; }
        public virtual ArquivoBinario Arquivo { get; protected set; }
    }
}
