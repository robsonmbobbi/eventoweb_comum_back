using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using NHibernate.Mapping.ByCode;
using NHibernate.Mapping.ByCode.Conformist;

namespace EventoWeb.Comum.Persistencia.Mapeamentos
{
    public class AnexoModeloMensagemMapping : ClassMapping<AnexoModeloMensagem>
    {
        public AnexoModeloMensagemMapping()
        {
            Table("anexos_modelo_mensagem");
            Id(x => x.Id, m =>
            {
                m.Access(Accessor.NoSetter);
                m.Column("id");
                m.Generator(Generators.Native, g =>
                {
                    g.Params(new { sequence = "gen_anexo_modelo_mensagem" });
                });
            });

            Component(x => x.NomeArquivo, c =>
            {
                c.Access(Accessor.Property);
                c.Property(y => y.Valor, m =>
                {
                    m.Access(Accessor.NoSetter);
                    m.Column("nome_arquivo");
                    m.Length(200);
                    m.NotNullable(true);
                });
            });

            ManyToOne(x => x.Arquivo, m =>
            {
                m.Access(Accessor.Property);
                m.Cascade(Cascade.All | Cascade.DeleteOrphans);
                m.Column("id_arquivo");
                m.NotNullable(true);
            });
        }
    }
}
