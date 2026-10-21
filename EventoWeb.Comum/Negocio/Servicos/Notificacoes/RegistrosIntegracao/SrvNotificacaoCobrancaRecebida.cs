using EventoWeb.Comum.Negocio.Entidades.Financeiro;
using EventoWeb.Comum.Negocio.Entidades.IntegracaoFinanceira;
using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using EventoWeb.Comum.Negocio.ObjetosValor;
using EventoWeb.Comum.Negocio.Repositorios;
using EventoWeb.Comum.Negocio.Servicos.Notificacoes;
using System.Text.Json;

namespace EventoWeb.Comum.Negocio.Servicos.Notificacoes.RegistrosIntegracao
{
    public class SrvNotificacaoCobrancaRecebida(IModelosMensagemNotificacao modelosNotificacao, IMensagens mensagens, IEnvioNotificacao envioNotificacao)
    {
        private readonly IModelosMensagemNotificacao m_ModelosNotificacao = modelosNotificacao;
        private readonly IMensagens m_Mensagens = mensagens;
        private readonly IEnvioNotificacao m_EnvioNotificacao = envioNotificacao;

        public void Notificar(RegistroIntegracaoFinanceira registro)
        {
            var modelos = m_ModelosNotificacao.ListarPorTipo(registro.Evento.Id, EnumTipoNotificacao.PagamentoRecebido);
            foreach (var modelo in modelos)
            {
                var tipoTransacao = "";
                switch (registro.Tipo)
                {
                    case EnumTipoPagamento.CartaoCredito:
                        tipoTransacao = "Cartão Crédito";
                        break;
                    case EnumTipoPagamento.PIX:
                        tipoTransacao = "PIX";
                        break;
                }

                var jsonVariaveis = modelo is ModeloMensagemWhatsapp
                    ? FormatacaoVariaveis.Serializar(new Dictionary<string, string>
                    {
                        ["evento"] = FormatacaoVariaveis.Texto(modelo.Evento.Nome.Valor),
                        ["valor"] = FormatacaoVariaveis.Valor(registro.Transacao.Valor.Valor),
                        ["forma_pagamento"] = FormatacaoVariaveis.Texto(tipoTransacao, "Nenhum"),
                        ["contato_secretaria"] = FormatacaoVariaveis.Texto(modelo.Evento.ContatoSecretaria?.Valor)
                    })
                    : JsonSerializer.Serialize(
                        new
                        {
                            NomeEvento = modelo.Evento.Nome.Valor,
                            TipoTransacao = tipoTransacao,
                            registro.Transacao.Valor.Valor,
                            ContatoSecretaria = modelo.Evento.ContatoSecretaria?.Valor
                        }
                    );

                var mensagem = new MensagemNotificacao(
                    modelo,
                    new String500(modelo.ObterDestinatario(registro.Conta.Pessoa)),
                    new StringClob(jsonVariaveis)
                );
                m_Mensagens.Incluir(mensagem);
                m_EnvioNotificacao.EnviarERegistrar(m_Mensagens, mensagem);
            }
        }
    }
}
