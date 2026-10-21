using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using EventoWeb.Comum.Negocio.Entidades;

namespace EventoWeb.Comum.Negocio.Servicos.Notificacoes
{
    /// <summary>
    /// Formata as variáveis dos templates de WhatsApp da Meta: templates não têm lógica,
    /// nenhuma variável pode ir vazia e os valores não podem ter quebra de linha, tab
    /// ou 4+ espaços seguidos.
    /// </summary>
    public static class FormatacaoVariaveis
    {
        public const string Nenhuma = "Nenhuma";
        public const string NaoInformado = "Não informado";

        private static readonly CultureInfo CulturaBR = new("pt-BR");
        private static readonly Regex EspacosEQuebras = new(@"\s+", RegexOptions.Compiled);

        public static string Texto(string? valor, string padrao = NaoInformado)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return padrao;

            return EspacosEQuebras.Replace(valor, " ").Trim();
        }

        public static string SimNao(bool valor) => valor ? "Sim" : "Não";

        public static string Valor(decimal valor) => valor.ToString("N2", CulturaBR);

        public static string CpfMascarado(string cpf)
        {
            if (cpf.Length != 11)
                return NaoInformado;

            return $"***.{cpf.Substring(3, 3)}.{cpf.Substring(6, 3)}-**";
        }

        public static string Celular(string numero)
        {
            return numero.Length switch
            {
                11 => $"({numero[..2]}) {numero[2]} {numero.Substring(3, 4)}-{numero[7..]}",
                10 => $"({numero[..2]}) {numero.Substring(2, 4)}-{numero[6..]}",
                _ => Texto(numero)
            };
        }

        public static string PrimeiroNome(string nomeCompleto)
        {
            var texto = Texto(nomeCompleto);
            return texto.Split(' ')[0];
        }

        public static string Responsaveis(string? responsavel1, string? responsavel2)
        {
            var nomes = new[] { responsavel1, responsavel2 }
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Select(n => Texto(n))
                .ToList();

            return nomes.Count == 0 ? NaoInformado : string.Join(" e ", nomes);
        }

        public static string TipoPedido(EnumTipoPedido tipo)
        {
            return tipo switch
            {
                EnumTipoPedido.Debito => "Débito",
                EnumTipoPedido.Desconto => "Solicitação de desconto",
                EnumTipoPedido.Isencao => "Solicitação de isenção",
                _ => tipo.ToString()
            };
        }

        public static string TipoInscricao(Inscricao inscricao)
        {
            if (inscricao is InscricaoInfantil)
                return "Infantil";

            return (inscricao as InscricaoParticipante)?.Tipo switch
            {
                EnumTipoParticipante.ParticipanteTrabalhador => "Participante e trabalhador",
                EnumTipoParticipante.Trabalhador => "Trabalhador",
                _ => "Participante"
            };
        }

        public static string Serializar(IDictionary<string, string> variaveis) => JsonSerializer.Serialize(variaveis);
    }
}
