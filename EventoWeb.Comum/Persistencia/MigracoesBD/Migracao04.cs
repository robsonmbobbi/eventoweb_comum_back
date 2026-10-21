using FluentMigrator;
using System.Data;

namespace EventoWeb.Comum.Persistencia.MigracoesBD
{
    [Migration(201020261601000)]
    public class Migracao04 : Migration
    {
        public override void Down()
        {
            Delete.Table("anexos_modelo_mensagem");

            Delete.Column("contato_secretaria").FromTable("eventos");

            Execute.Sql("UPDATE modelos_mensagem_notificacao SET mensagem = '' WHERE mensagem IS NULL;");
            Alter.Column("mensagem").OnTable("modelos_mensagem_notificacao")
                .AsString(int.MaxValue).NotNullable();

            Delete.Column("nome_template_whatsapp").FromTable("modelos_mensagem_notificacao");
            Delete.Column("idioma_template_whatsapp").FromTable("modelos_mensagem_notificacao");
        }

        public override void Up()
        {
            AlterarModelosMensagemNotificacao();
            CriarAnexosModeloMensagem();

            Alter.Table("eventos")
                .AddColumn("contato_secretaria").AsString(200).Nullable();
        }

        private void AlterarModelosMensagemNotificacao()
        {
            Alter.Table("modelos_mensagem_notificacao")
                .AddColumn("nome_template_whatsapp").AsString(200).Nullable()
                .AddColumn("idioma_template_whatsapp").AsString(100).Nullable();

            // WhatsApp usa template da Meta: o texto não fica mais no modelo.
            Alter.Column("mensagem").OnTable("modelos_mensagem_notificacao")
                .AsString(int.MaxValue).Nullable();

            // meio = 1 -> EnumMeioNotificacao.WhatsApp
            Execute.Sql(@"
                UPDATE modelos_mensagem_notificacao
                SET idioma_template_whatsapp = 'pt_BR'
                WHERE meio = 1;
            ");
        }

        private void CriarAnexosModeloMensagem()
        {
            Create.Table("anexos_modelo_mensagem")
                .WithColumn("id").AsInt32().PrimaryKey().Identity()
                .WithColumn("id_modelo").AsInt32().NotNullable()
                    .ForeignKey("fk_amm_mmn", "modelos_mensagem_notificacao", "id").OnUpdate(Rule.Cascade).OnDelete(Rule.Cascade)
                .WithColumn("nome_arquivo").AsString(200).NotNullable()
                .WithColumn("id_arquivo").AsInt32().NotNullable()
                    .ForeignKey("fk_amm_arqbin", "arquivos_binarios", "id").OnUpdate(Rule.Cascade);
        }
    }
}
