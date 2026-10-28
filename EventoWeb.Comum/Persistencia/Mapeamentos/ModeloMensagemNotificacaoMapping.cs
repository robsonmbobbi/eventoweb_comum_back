using EventoWeb.Comum.Negocio.Entidades.Notificacoes;
using NHibernate;
using NHibernate.Mapping.ByCode;
using NHibernate.Mapping.ByCode.Conformist;

namespace EventoWeb.Comum.Persistencia.Mapeamentos
{
    public class ModeloMensagemNotificacaoMapping : ClassMapping<ModeloMensagemNotificacao>
    {
        public ModeloMensagemNotificacaoMapping()
        {
            Table("modelos_mensagem_notificacao");

            // A própria coluna "meio" identifica a subclasse (e-mail ou WhatsApp).
            Discriminator(d =>
            {
                d.Column("meio");
                d.Type(NHibernateUtil.Int16);
                d.NotNullable(true);
            });

            // Sem isso o NHibernate usa o nome da classe como valor, que não converte para Int16.
            DiscriminatorValue(-1);

            Abstract(true);

            Id(x => x.Id, m =>
            {
                m.Access(Accessor.NoSetter);
                m.Column("id");
                m.Generator(Generators.Native, g =>
                {
                    g.Params(new { sequence = "gen_modelo_mensagem_notificacao" });
                });
            });

            ManyToOne(x => x.Evento, m =>
            {
                m.Access(Accessor.Property);
                m.Column("id_evento");
                m.NotNullable(true);
            });

            // Somente leitura: o valor gravado é o do discriminador.
            Property(x => x.Meio, m =>
            {
                m.Access(Accessor.Property);
                m.Column("meio");
                m.Type<EnumGeneric<EnumMeioNotificacao>>();
                m.NotNullable(true);
                m.Insert(false);
                m.Update(false);
            });

            Property(x => x.Tipo, m =>
            {
                m.Access(Accessor.Property);
                m.Column("tipo");
                m.Type<EnumGeneric<EnumTipoNotificacao>>();
                m.NotNullable(true);
            });

            Component(x => x.Nome, c =>
            {
                c.Access(Accessor.Property);
                c.Property(y => y.Valor, m =>
                {
                    m.Access(Accessor.NoSetter);
                    m.Column("nome");
                    m.Length(200);
                    m.NotNullable(true);
                });
            });

            Property(x => x.Ativo, m =>
            {
                m.Column("ativo");
                m.Access(Accessor.Property);
                m.NotNullable(true);
            });

            Bag(x => x.Anexos, m =>
            {
                m.Access(Accessor.NoSetter);
                m.Key(k =>
                {
                    k.Column("id_modelo");
                    k.NotNullable(true);
                });
                m.Cascade(Cascade.All | Cascade.DeleteOrphans);
            }, r => r.OneToMany());
        }
    }

    public class ModeloMensagemEmailMapping : SubclassMapping<ModeloMensagemEmail>
    {
        public ModeloMensagemEmailMapping()
        {
            DiscriminatorValue(0);

            Component(x => x.Assunto, c =>
            {
                c.Access(Accessor.Property);
                c.Property(y => y.Valor, m =>
                {
                    m.Access(Accessor.NoSetter);
                    m.Column("assunto");
                    m.Length(200);
                    m.NotNullable(false);
                });
            });

            Component(x => x.Mensagem, c =>
            {
                c.Access(Accessor.Property);
                c.Property(o => o.Valor, m => {
                    m.Access(Accessor.NoSetter);
                    m.NotNullable(false);
                    m.Column("mensagem");
                    m.Type(NHibernateUtil.StringClob);
                });
            });
        }
    }

    public class ModeloMensagemWhatsappMapping : SubclassMapping<ModeloMensagemWhatsapp>
    {
        public ModeloMensagemWhatsappMapping()
        {
            DiscriminatorValue(1);

            Component(x => x.NomeTemplate, c =>
            {
                c.Access(Accessor.Property);
                c.Property(y => y.Valor, m =>
                {
                    m.Access(Accessor.NoSetter);
                    m.Column("nome_template_whatsapp");
                    m.Length(200);
                    m.NotNullable(false);
                });
            });

            Component(x => x.IdiomaTemplate, c =>
            {
                c.Access(Accessor.Property);
                c.Property(y => y.Valor, m =>
                {
                    m.Access(Accessor.NoSetter);
                    m.Column("idioma_template_whatsapp");
                    m.Length(100);
                    m.NotNullable(false);
                });
            });
        }
    }
}
