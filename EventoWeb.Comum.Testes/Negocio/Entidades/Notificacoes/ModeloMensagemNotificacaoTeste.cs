using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Comum.Negocio.ObjetosValor;
using static EventoWeb.Comum.Testes.Negocio.Fixtures.EventosFixtures;
using static EventoWeb.Comum.Testes.Negocio.Fixtures.NotificacoesFixtures;
using static EventoWeb.Comum.Testes.Negocio.Fixtures.PessoasFixtures;

namespace EventoWeb.Comum.Testes.Negocio.Notificacoes
{
    public class ModeloMensagemEmailTeste
    {
        [Fact]
        public void CriarModeloComDadosValidos_DeveDefinirPropriedadesCorretas()
        {
            var evento = CriarEventoValido();
            var nome = new String200("Modelo de Teste");
            var assunto = new String200("Assunto de Teste");
            var mensagem = new StringClob("Mensagem de teste");

            var modelo = new ModeloMensagemEmail(evento, EnumTipoNotificacao.InscricaoAceita, nome, assunto, mensagem);

            Assert.Equal(evento, modelo.Evento);
            Assert.Equal(EnumMeioNotificacao.EMail, modelo.Meio);
            Assert.Equal(EnumTipoNotificacao.InscricaoAceita, modelo.Tipo);
            Assert.Equal(nome, modelo.Nome);
            Assert.Equal(assunto, modelo.Assunto);
            Assert.Equal(mensagem, modelo.Mensagem);
            Assert.True(modelo.Ativo);
            Assert.Empty(modelo.Anexos);
        }

        [Fact]
        public void CriarModeloComEventoNulo_DeveLancarExcecao()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new ModeloMensagemEmail(null!, EnumTipoNotificacao.InscricaoAceita, new String200("Modelo"), new String200("Assunto"), new StringClob("Mensagem")));
        }

        [Fact]
        public void CriarModeloComNomeNulo_DeveLancarExcecao()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new ModeloMensagemEmail(CriarEventoValido(), EnumTipoNotificacao.InscricaoAceita, null!, new String200("Assunto"), new StringClob("Mensagem")));
        }

        [Fact]
        public void CriarModeloComAssuntoNulo_DeveLancarExcecao()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new ModeloMensagemEmail(CriarEventoValido(), EnumTipoNotificacao.InscricaoAceita, new String200("Modelo"), null!, new StringClob("Mensagem")));
        }

        [Fact]
        public void CriarModeloComMensagemNula_DeveLancarExcecao()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new ModeloMensagemEmail(CriarEventoValido(), EnumTipoNotificacao.InscricaoAceita, new String200("Modelo"), new String200("Assunto"), null!));
        }

        [Theory]
        [InlineData(EnumTipoNotificacao.InscricaoRecebidaAdulto)]
        [InlineData(EnumTipoNotificacao.InscricaoRecebidaInfantil)]
        [InlineData(EnumTipoNotificacao.InscricaoAceita)]
        [InlineData(EnumTipoNotificacao.InscricaoRejeitada)]
        [InlineData(EnumTipoNotificacao.PedidoRealizado)]
        [InlineData(EnumTipoNotificacao.PagamentoRecebido)]
        [InlineData(EnumTipoNotificacao.NovoPagamento)]
        public void CriarModeloComDiferentesTiposNotificacao_DeveArmazenarTipoCorreto(EnumTipoNotificacao tipo)
        {
            var modelo = CriarModeloEmailValido(tipo);

            Assert.Equal(tipo, modelo.Tipo);
        }

        [Fact]
        public void IncluirVariosAnexos_DeveManterTodos()
        {
            var modelo = CriarModeloEmailValido();

            modelo.IncluirAnexo(CriarAnexoValido("Regulamento.pdf"));
            modelo.IncluirAnexo(CriarAnexoValido("Programacao.pdf"));

            Assert.Equal(2, modelo.Anexos.Count());
        }

        [Fact]
        public void RemoverAnexo_DeveRetirarDaLista()
        {
            var modelo = CriarModeloEmailValido();
            var anexo = CriarAnexoValido();
            modelo.IncluirAnexo(anexo);

            modelo.RemoverAnexo(anexo);

            Assert.Empty(modelo.Anexos);
        }

        [Fact]
        public void IncluirAnexoNulo_DeveLancarExcecao()
        {
            Assert.Throws<ArgumentNullException>(() => CriarModeloEmailValido().IncluirAnexo(null!));
        }

        [Fact]
        public void ObterDestinatario_DeveRetornarEmailDaPessoa()
        {
            var pessoa = CriarPessoaValida();

            Assert.Equal(pessoa.Email.Endereco, CriarModeloEmailValido().ObterDestinatario(pessoa));
        }

        [Fact]
        public void MudarPropriedadeAtivo_DeveAtualizarValor()
        {
            var modelo = CriarModeloEmailValido();

            modelo.Ativo = false;

            Assert.False(modelo.Ativo);
        }
    }

    public class ModeloMensagemWhatsappTeste
    {
        [Fact]
        public void CriarModeloComDadosValidos_DeveDefinirPropriedadesCorretas()
        {
            var evento = CriarEventoValido();
            var nomeTemplate = new String200("inscricao_recebida");

            var modelo = new ModeloMensagemWhatsapp(evento, EnumTipoNotificacao.InscricaoRecebidaAdulto, new String200("Modelo"), nomeTemplate);

            Assert.Equal(evento, modelo.Evento);
            Assert.Equal(EnumMeioNotificacao.WhatsApp, modelo.Meio);
            Assert.Equal(EnumTipoNotificacao.InscricaoRecebidaAdulto, modelo.Tipo);
            Assert.Equal(nomeTemplate, modelo.NomeTemplate);
            Assert.True(modelo.Ativo);
            Assert.Null(modelo.Anexo);
        }

        [Fact]
        public void CriarModeloSemIdioma_DeveUsarPtBR()
        {
            Assert.Equal("pt_BR", CriarModeloWhatsappValido().IdiomaTemplate.Valor);
        }

        [Fact]
        public void CriarModeloComIdioma_DeveArmazenarIdiomaInformado()
        {
            var modelo = new ModeloMensagemWhatsapp(CriarEventoValido(), EnumTipoNotificacao.InscricaoAceita,
                new String200("Modelo"), new String200("inscricao_aceita"), new String100("en_US"));

            Assert.Equal("en_US", modelo.IdiomaTemplate.Valor);
        }

        [Fact]
        public void CriarModeloComNomeTemplateNulo_DeveLancarExcecao()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new ModeloMensagemWhatsapp(CriarEventoValido(), EnumTipoNotificacao.InscricaoAceita, new String200("Modelo"), null!));
        }

        [Fact]
        public void DefinirAnexo_DeveManterApenasUm()
        {
            var modelo = CriarModeloWhatsappValido();
            var segundo = CriarAnexoValido("Regulamento2.pdf");

            modelo.DefinirAnexo(CriarAnexoValido("Regulamento1.pdf"));
            modelo.DefinirAnexo(segundo);

            Assert.Single(modelo.Anexos);
            Assert.Same(segundo, modelo.Anexo);
        }

        [Fact]
        public void DefinirAnexoNulo_DeveRemoverAnexo()
        {
            var modelo = CriarModeloWhatsappValido();
            modelo.DefinirAnexo(CriarAnexoValido());

            modelo.DefinirAnexo(null);

            Assert.Null(modelo.Anexo);
            Assert.Empty(modelo.Anexos);
        }

        [Fact]
        public void ObterDestinatario_DeveRetornarCelularWhatsappDaPessoa()
        {
            var pessoa = CriarPessoaValida();

            Assert.Equal(pessoa.CelularWP.Numero, CriarModeloWhatsappValido().ObterDestinatario(pessoa));
        }
    }
}
