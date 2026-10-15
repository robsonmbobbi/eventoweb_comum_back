using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Comum.Negocio.Servicos;
using EventoWeb.Comum.Negocio.Servicos.IntegracaoFinanceira;
using static EventoWeb.Comum.Testes.Negocio.Fixtures.FinanceiroFixtures;
using static EventoWeb.Comum.Testes.Negocio.Fixtures.PedidosFixtures;

namespace EventoWeb.Comum.Testes.Negocio.Servicos.IntegracaoFinanceira
{
    public class SrvCriacaoCobrancaTeste
    {
        private class IntegracaoExternaFake(EnumStatusTransacao status) : IIntegracaoExterna
        {
            public DadosCartaoCredito? DadosCartaoRecebidos { get; private set; }
            public int? NumeroParcelasRecebido { get; private set; }

            public Task<DadosRetornoIntegracaoExterna> CriarCobranca(IntegracaoFinanceiraPorFormaPag integrador, Pedido pedido, int? numeroParcelas, DadosCartaoCredito? dadosCartao = null)
            {
                DadosCartaoRecebidos = dadosCartao;
                NumeroParcelasRecebido = numeroParcelas;
                return Task.FromResult(new DadosRetornoIntegracaoExterna
                {
                    IdTransacao = "pay_123",
                    TipoTransacao = EnumTipoPagamento.CartaoCredito,
                    Status = status,
                    Valor = pedido.Valor.Valor
                });
            }

            public Task<DadosRetornoIntegracaoExterna> CriarCobrancaPorConta(IntegracaoFinanceiraPorFormaPag integrador, Conta conta, decimal valor, EnumTipoPagamento tipoPagamento, int? numeroParcelas, DadosCartaoCredito? dadosCartao = null)
                => throw new NotImplementedException();

            public Task<DadosRetornoIntegracaoExterna?> ConsultarCobranca(IntegradorFinanceiro integrador, string identificador)
                => throw new NotImplementedException();
        }

        private class IntegracoesFake(IntegracaoFinanceiraPorFormaPag integracao) : IIntegracaoFinanceiraPorFormasPagamentos
        {
            public IntegracaoFinanceiraPorFormaPag ObterPorFormaPagamento(int idEvento, int idForma) => integracao;
            public void Incluir(IntegracaoFinanceiraPorFormaPag objeto) { }
            public void Excluir(IntegracaoFinanceiraPorFormaPag objeto) { }
            public void Atualizar(IntegracaoFinanceiraPorFormaPag objeto) { }
            public IntegracaoFinanceiraPorFormaPag? Obter(int id) => integracao;
        }

        private class PersistenciaFake<T> : IPersistencia<T>
        {
            public List<T> Incluidos { get; } = [];
            public void Incluir(T objeto) => Incluidos.Add(objeto);
            public void Excluir(T objeto) { }
            public void Atualizar(T objeto) { }
            public T? Obter(int id) => default;
        }

        private static DadosCartaoCredito CriarDadosCartao() => new()
        {
            NumeroCartao = "5162306219378829",
            NomeImpressoCartao = "FULANO DE TAL",
            MesExpiracao = "05",
            AnoExpiracao = "2030",
            CodigoSeguranca = "318",
            NomeTitular = "Fulano de Tal",
            EmailTitular = "fulano@teste.com",
            CpfOuCnpjTitular = "24971563792",
            CepTitular = "89223005",
            NumeroEnderecoTitular = "277",
            TelefoneTitular = "4738010919",
            IpRemoto = "127.0.0.1"
        };

        private static (SrvCriacaoCobranca servico, IntegracaoExternaFake integracaoExterna, PersistenciaFake<RegistroIntegracaoFinanceira> registros, Pedido pedido)
            Montar(EnumStatusTransacao status)
        {
            var pedido = CriarPedidoDeDebitoValido();
            var integrador = CriarIntegradorFinanceiroValido(evento: pedido.Evento);
            var integracao = new IntegracaoFinanceiraPorFormaPag(pedido.Evento, integrador, pedido.FormaPagamento!);
            var integracaoExterna = new IntegracaoExternaFake(status);
            var registros = new PersistenciaFake<RegistroIntegracaoFinanceira>();

            var servico = new SrvCriacaoCobranca(
                new Dictionary<EnumIntegracaoExterna, IIntegracaoExterna> { { EnumIntegracaoExterna.Asaas, integracaoExterna } },
                new IntegracoesFake(integracao),
                registros,
                new PersistenciaFake<Pedido>());

            return (servico, integracaoExterna, registros, pedido);
        }

        [Fact]
        public void Criar_ComDadosCartao_DeveRepassarDadosEParcelasParaIntegracao()
        {
            var (servico, integracaoExterna, _, pedido) = Montar(EnumStatusTransacao.Recebida);
            var dadosCartao = CriarDadosCartao();

            servico.Criar(pedido, 3, dadosCartao);

            Assert.Same(dadosCartao, integracaoExterna.DadosCartaoRecebidos);
            Assert.Equal(3, integracaoExterna.NumeroParcelasRecebido);
        }

        [Fact]
        public void Criar_QuandoCartaoAprovado_DeveConcluirRegistroECriarTransacao()
        {
            var (servico, _, registros, pedido) = Montar(EnumStatusTransacao.Recebida);

            servico.Criar(pedido, 1, CriarDadosCartao());

            var registro = Assert.Single(registros.Incluidos);
            Assert.Equal(EnumSituacaoIntegracao.Concluido, registro.Situacao);
            Assert.NotNull(registro.Transacao);
            Assert.Single(pedido.Conta.Transacoes);
        }

        [Fact]
        public void Criar_QuandoCobrancaPendente_NaoDeveCriarTransacao()
        {
            var (servico, _, registros, pedido) = Montar(EnumStatusTransacao.Pendente);

            servico.Criar(pedido, 1, CriarDadosCartao());

            var registro = Assert.Single(registros.Incluidos);
            Assert.NotEqual(EnumSituacaoIntegracao.Concluido, registro.Situacao);
            Assert.Empty(pedido.Conta.Transacoes);
        }
    }
}
