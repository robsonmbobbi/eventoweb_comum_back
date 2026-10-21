using EventoWeb.Comum.Negocio.Entidades;
using EventoWeb.Comum.Negocio.Servicos.Notificacoes;
using static EventoWeb.Comum.Testes.Negocio.Fixtures.InscricoesFixtures;

namespace EventoWeb.Comum.Testes.Negocio.Servicos.Notificacoes
{
    public class FormatacaoVariaveisTeste
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Texto_Vazio_DeveRetornarPadrao(string? valor)
        {
            Assert.Equal("Não informado", FormatacaoVariaveis.Texto(valor));
            Assert.Equal("Nenhuma", FormatacaoVariaveis.Texto(valor, FormatacaoVariaveis.Nenhuma));
        }

        [Fact]
        public void Texto_ComQuebrasTabsEEspacos_DeveNormalizar()
        {
            Assert.Equal("Linha 1 Linha 2 fim", FormatacaoVariaveis.Texto(" Linha 1\r\nLinha 2\t     fim "));
        }

        [Fact]
        public void SimNao_DeveConverterBooleano()
        {
            Assert.Equal("Sim", FormatacaoVariaveis.SimNao(true));
            Assert.Equal("Não", FormatacaoVariaveis.SimNao(false));
        }

        [Theory]
        [InlineData(150, "150,00")]
        [InlineData(1234.5, "1.234,50")]
        [InlineData(0, "0,00")]
        public void Valor_DeveFormatarNoPadraoBrasileiroSemSimbolo(decimal valor, string esperado)
        {
            Assert.Equal(esperado, FormatacaoVariaveis.Valor(valor));
        }

        [Fact]
        public void CpfMascarado_DeveOcultarInicioEDigitos()
        {
            Assert.Equal("***.456.789-**", FormatacaoVariaveis.CpfMascarado("12345678909"));
        }

        [Theory]
        [InlineData("37998025998", "(37) 9 9802-5998")]
        [InlineData("3732215000", "(37) 3221-5000")]
        public void Celular_DeveFormatar(string numero, string esperado)
        {
            Assert.Equal(esperado, FormatacaoVariaveis.Celular(numero));
        }

        [Fact]
        public void PrimeiroNome_DeveRetornarPrimeiraPalavra()
        {
            Assert.Equal("Maria", FormatacaoVariaveis.PrimeiroNome("  Maria  da Silva"));
        }

        [Theory]
        [InlineData("Maria Souza", "João Souza", "Maria Souza e João Souza")]
        [InlineData("Maria Souza", null, "Maria Souza")]
        [InlineData(null, null, "Não informado")]
        public void Responsaveis_DeveJuntarOsQueExistirem(string? r1, string? r2, string esperado)
        {
            Assert.Equal(esperado, FormatacaoVariaveis.Responsaveis(r1, r2));
        }

        [Theory]
        [InlineData(EnumTipoPedido.Debito, "Débito")]
        [InlineData(EnumTipoPedido.Desconto, "Solicitação de desconto")]
        [InlineData(EnumTipoPedido.Isencao, "Solicitação de isenção")]
        public void TipoPedido_DeveRetornarRotulo(EnumTipoPedido tipo, string esperado)
        {
            Assert.Equal(esperado, FormatacaoVariaveis.TipoPedido(tipo));
        }

        [Fact]
        public void TipoInscricao_ParticipanteSemTipo_DeveRetornarParticipante()
        {
            Assert.Equal("Participante", FormatacaoVariaveis.TipoInscricao(CriarInscricaoParticipanteValida()));
        }

        [Fact]
        public void TipoInscricao_Trabalhador_DeveRetornarTrabalhador()
        {
            var inscricao = CriarInscricaoParticipanteValida();
            inscricao.Tipo = EnumTipoParticipante.Trabalhador;

            Assert.Equal("Trabalhador", FormatacaoVariaveis.TipoInscricao(inscricao));
        }
    }
}
