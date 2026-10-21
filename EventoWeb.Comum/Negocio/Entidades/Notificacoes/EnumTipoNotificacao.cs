namespace EventoWeb.Comum.Negocio.Entidades.Notificacoes
{
    // Valores explícitos: o tipo é gravado como inteiro no banco.
    public enum EnumTipoNotificacao
    {
        InscricaoRecebidaAdulto = 0,
        InscricaoAceita = 1,
        InscricaoRejeitada = 2,
        PedidoRealizado = 3,
        PagamentoRecebido = 4,
        NovoPagamento = 5,
        InscricaoRecebidaInfantil = 6
    }
}
