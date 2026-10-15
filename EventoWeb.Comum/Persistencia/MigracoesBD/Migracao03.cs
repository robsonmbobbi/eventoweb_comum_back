using FluentMigrator;

namespace EventoWeb.Comum.Persistencia.MigracoesBD
{
    [Migration(141020261200000)]
    public class Migracao03 : Migration
    {
        public override void Down()
        {
            Delete.Column("ambiente").FromTable("integradores_financeiros");
        }

        public override void Up()
        {
            Alter.Table("integradores_financeiros")
                .AddColumn("ambiente")
                .AsInt16()
                .NotNullable()
                .WithDefaultValue(0);
        }
    }
}
