using FluentNHibernate.Mapping;
using FlowLead.Dominio.Leads.Entidades;

namespace FlowLead.Infra.Leads.Mapeamentos;

public class StageMap : ClassMap<Stage>
{
    public StageMap()
    {
        Table("stages");

        Id(x => x.Id).Column("id").GeneratedBy.Sequence("stages_id_seq");
        Map(x => x.Nome).Column("nome").Length(100).Not.Nullable();
        Map(x => x.Ordem).Column("ordem").Not.Nullable();
    }
}