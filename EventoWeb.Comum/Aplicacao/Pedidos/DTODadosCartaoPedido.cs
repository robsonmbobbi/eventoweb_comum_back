namespace EventoWeb.Comum.Aplicacao.Pedidos;

public class DTODadosCartaoPedido
{
    public string NumeroCartao { get; set; }
    public string NomeImpressoCartao { get; set; }
    public string MesExpiracao { get; set; }
    public string AnoExpiracao { get; set; }
    public string CodigoSeguranca { get; set; }
    public string NomeTitular { get; set; }
    public string EmailTitular { get; set; }
    public string CpfOuCnpjTitular { get; set; }
    public string CepTitular { get; set; }
    public string NumeroEnderecoTitular { get; set; }
    public string? ComplementoEnderecoTitular { get; set; }
    public string TelefoneTitular { get; set; }
}
