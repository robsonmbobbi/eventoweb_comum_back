using EventoWeb.Comum.Aplicacao.Inscricoes;
using EventoWeb.Comum.Negocio.Repositorios;

namespace EventoWeb.Comum.Aplicacao.Pessoas;

public class AppPessoaPesquisaCPF : AppBase
{
    private readonly IPessoas m_Pessoas;

    public AppPessoaPesquisaCPF(IContexto contexto, IPessoas pessoas) : base(contexto)
    {
        m_Pessoas = pessoas;
    }

    public DTOPessoa? Pesquisar(string cpf)
    {
        DTOPessoa? dto = null;

        ExecutarSeguramente(() =>
        {
            dto = m_Pessoas.ObterPorCPF(cpf)?.Converter();
        });

        return dto;
    }
}
