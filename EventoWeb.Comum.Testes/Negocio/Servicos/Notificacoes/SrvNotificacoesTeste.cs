using System.Text.Json;
using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Comum.Negocio.Servicos.Notificacoes;
using EventoWeb.Comum.Negocio.Servicos.Notificacoes.Inscricoes;
using EventoWeb.Comum.Negocio.Servicos.Notificacoes.Pedidos;
using static EventoWeb.Comum.Testes.Negocio.Fixtures.EventosFixtures;
using static EventoWeb.Comum.Testes.Negocio.Fixtures.InscricoesFixtures;
using static EventoWeb.Comum.Testes.Negocio.Fixtures.NotificacoesFixtures;
using static EventoWeb.Comum.Testes.Negocio.Fixtures.PedidosFixtures;
using static EventoWeb.Comum.Testes.Negocio.Fixtures.PessoasFixtures;

namespace EventoWeb.Comum.Testes.Negocio.Servicos.Notificacoes
{
    public class SrvNotificacoesTeste
    {
        private static readonly string[] VariaveisInscricao =
        [
            "primeiro_nome", "evento", "tipo", "nome_cracha", "dorme_evento", "observacoes", "nome_completo",
            "cpf", "email", "celular", "alergia_alimentos", "diabetico", "vegetariano", "usa_adocante", "contato_secretaria"
        ];

        private class ModelosFake(params ModeloMensagemNotificacao[] modelos) : IModelosMensagemNotificacao
        {
            public List<EnumTipoNotificacao> TiposConsultados { get; } = [];

            public IList<ModeloMensagemNotificacao> ListarPorTipo(int idEvento, EnumTipoNotificacao tipo)
            {
                TiposConsultados.Add(tipo);
                return modelos.Where(m => m.Tipo == tipo).ToList();
            }

            public void Incluir(ModeloMensagemNotificacao objeto) { }
            public void Excluir(ModeloMensagemNotificacao objeto) { }
            public void Atualizar(ModeloMensagemNotificacao objeto) { }
            public ModeloMensagemNotificacao? Obter(int id) => null;
        }

        private class MensagensFake : IMensagens
        {
            public List<MensagemNotificacao> Incluidas { get; } = [];
            public IList<MensagemNotificacao> ListarPendentesPorMeio(EnumMeioNotificacao meio) => [];
            public void Incluir(MensagemNotificacao objeto) => Incluidas.Add(objeto);
            public void Excluir(MensagemNotificacao objeto) { }
            public void Atualizar(MensagemNotificacao objeto) { }
            public MensagemNotificacao? Obter(int id) => null;
        }

        private class EnvioFake : IEnvioNotificacao
        {
            public Task Enviar(MensagemNotificacao mensagem) => Task.CompletedTask;
        }

        private static Dictionary<string, string> LerVariaveis(MensagemNotificacao mensagem)
            => JsonSerializer.Deserialize<Dictionary<string, string>>(mensagem.VariaveisJson!.Valor)!;

        private static Evento CriarEventoComContato()
        {
            var evento = CriarEventoValido();
            evento.ContatoSecretaria = new String200("Luísa – (37) 9 9802-5998");
            return evento;
        }

        private static Pessoa CriarAdultoComNome(string nome)
        {
            var pessoa = CriarAdulto();
            pessoa.Nome = new String200(nome);
            return pessoa;
        }

        [Fact]
        public void NotificarInscricaoAdulto_WhatsApp_DeveGerarVariaveisDoTemplate()
        {
            var evento = CriarEventoComContato();
            var inscricao = CriarInscricaoParticipanteValida(evento, CriarAdultoComNome("Maria da Silva"));
            var modelos = new ModelosFake(CriarModeloWhatsappValido(EnumTipoNotificacao.InscricaoRecebidaAdulto, evento));
            var mensagens = new MensagensFake();

            new SrvNotificacaoInscricao(modelos, mensagens, new EnvioFake())
                .Notificar([inscricao], EnumTipoNotificacaoInscricao.InscricaoRecebida);

            var mensagem = Assert.Single(mensagens.Incluidas);
            var variaveis = LerVariaveis(mensagem);
            Assert.Equal(VariaveisInscricao.OrderBy(v => v), variaveis.Keys.OrderBy(v => v));
            Assert.All(variaveis.Values, v => Assert.False(string.IsNullOrWhiteSpace(v)));
            Assert.Equal("Maria", variaveis["primeiro_nome"]);
            Assert.Equal("Nenhuma", variaveis["observacoes"]);
            Assert.Equal("Luísa – (37) 9 9802-5998", variaveis["contato_secretaria"]);
            Assert.StartsWith("***.", variaveis["cpf"]);
            Assert.Equal(inscricao.Pessoa.CelularWP.Numero, mensagem.Destinatario.Valor);
        }

        [Fact]
        public void NotificarInscricaoInfantil_DeveUsarModeloInfantilEIncluirResponsaveis()
        {
            var evento = CriarEventoComContato();
            var responsavel = CriarInscricaoParticipanteValida(evento, CriarAdultoComNome("Maria Souza"));
            var infantil = new InscricaoInfantil(CriarCrianca(), evento, responsavel, null, DateTime.Now, true);
            var modelos = new ModelosFake(
                CriarModeloWhatsappValido(EnumTipoNotificacao.InscricaoRecebidaAdulto, evento),
                CriarModeloWhatsappValido(EnumTipoNotificacao.InscricaoRecebidaInfantil, evento));
            var mensagens = new MensagensFake();

            new SrvNotificacaoInscricao(modelos, mensagens, new EnvioFake())
                .Notificar([infantil], EnumTipoNotificacaoInscricao.InscricaoRecebida);

            Assert.Equal([EnumTipoNotificacao.InscricaoRecebidaInfantil], modelos.TiposConsultados);
            var variaveis = LerVariaveis(Assert.Single(mensagens.Incluidas));
            Assert.Equal("Maria Souza", variaveis["responsaveis"]);
            Assert.Equal("Infantil", variaveis["tipo"]);
            Assert.Equal("Sim", variaveis["dorme_evento"]);
        }

        [Fact]
        public void NotificarInscricao_Email_DeveManterVariaveisAtuaisEUsarEmail()
        {
            var evento = CriarEventoComContato();
            var inscricao = CriarInscricaoParticipanteValida(evento);
            var modelos = new ModelosFake(CriarModeloEmailValido(EnumTipoNotificacao.InscricaoAceita, evento));
            var mensagens = new MensagensFake();

            new SrvNotificacaoInscricao(modelos, mensagens, new EnvioFake())
                .Notificar([inscricao], EnumTipoNotificacaoInscricao.InscricaoAceita);

            var mensagem = Assert.Single(mensagens.Incluidas);
            using var json = JsonDocument.Parse(mensagem.VariaveisJson!.Valor);
            Assert.True(json.RootElement.TryGetProperty("NomeCracha", out _));
            Assert.True(json.RootElement.TryGetProperty("ContatoSecretaria", out _));
            Assert.Equal(inscricao.Pessoa.Email.Endereco, mensagem.Destinatario.Valor);
        }

        [Fact]
        public void NotificarPedidoDebito_WhatsApp_DeveGerarVariaveisDoTemplate()
        {
            var evento = CriarEventoComContato();
            var pedido = CriarPedidoDeDebitoValido(evento: evento);
            var modelos = new ModelosFake(CriarModeloWhatsappValido(EnumTipoNotificacao.PedidoRealizado, evento));
            var mensagens = new MensagensFake();

            new SrvNotificacaoPedidoRealizado(modelos, mensagens, new EnvioFake()).Notificar(pedido);

            var variaveis = LerVariaveis(Assert.Single(mensagens.Incluidas));
            Assert.Equal(
                new[] { "contato_secretaria", "evento", "forma_pagamento", "tipo_pedido", "valor" },
                variaveis.Keys.OrderBy(v => v));
            Assert.Equal("100,00", variaveis["valor"]);
            Assert.Equal("Débito", variaveis["tipo_pedido"]);
            Assert.Equal(pedido.FormaPagamento!.Nome.Valor, variaveis["forma_pagamento"]);
        }

        [Fact]
        public void NotificarPedidoIsencao_WhatsApp_FormaPagamentoDeveSerNenhum()
        {
            var evento = CriarEventoComContato();
            var pedido = CriarPedidoDeIsencaoValido(evento: evento);
            var modelos = new ModelosFake(CriarModeloWhatsappValido(EnumTipoNotificacao.PedidoRealizado, evento));
            var mensagens = new MensagensFake();

            new SrvNotificacaoPedidoRealizado(modelos, mensagens, new EnvioFake()).Notificar(pedido);

            var variaveis = LerVariaveis(Assert.Single(mensagens.Incluidas));
            Assert.Equal("Nenhum", variaveis["forma_pagamento"]);
            Assert.Equal("Solicitação de isenção", variaveis["tipo_pedido"]);
        }

        [Fact]
        public void NotificarPedido_Email_NaoDeveEnviarDadosDePix()
        {
            var evento = CriarEventoComContato();
            var pedido = CriarPedidoDeDebitoValido(evento: evento);
            var modelos = new ModelosFake(CriarModeloEmailValido(EnumTipoNotificacao.PedidoRealizado, evento));
            var mensagens = new MensagensFake();

            new SrvNotificacaoPedidoRealizado(modelos, mensagens, new EnvioFake()).Notificar(pedido);

            using var json = JsonDocument.Parse(Assert.Single(mensagens.Incluidas).VariaveisJson!.Valor);
            Assert.False(json.RootElement.TryGetProperty("PixCopiaECola", out _));
            Assert.False(json.RootElement.TryGetProperty("ImagemQRCodePixBase64", out _));
            Assert.False(json.RootElement.TryGetProperty("LinkPagamento", out _));
        }
    }
}
