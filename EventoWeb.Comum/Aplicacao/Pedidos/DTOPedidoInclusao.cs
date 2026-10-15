using EventoWeb.Comum.Negocio.Entidades;

namespace EventoWeb.Comum.Aplicacao.Pedidos;

public class DTOPedidoInclusao
{
    public int IdEvento { get; set; }
    public IList<int> IdsInscricoes { get; set; }
    public decimal Valor { get; set; }
    public EnumTipoPedido Tipo { get; set; }
    public int? IdFormaPagamento { get; set; }
    public string NomePagador { get; set; }
    public string CPFPagador { get; set; }
    public string CelularPagador { get; set; }
    public string EmailPagador { get; set; }
    public int? NumeroParcelas { get; set; }
    public DTODadosCartaoPedido? DadosCartao { get; set; }
    public string? Motivo { get; set; }
}
