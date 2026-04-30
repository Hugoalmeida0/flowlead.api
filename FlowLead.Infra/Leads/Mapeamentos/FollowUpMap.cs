using FluentNHibernate.Mapping;
using FlowLead.Dominio.Leads.Entidades;

namespace FlowLead.Infra.Leads.Mapeamentos;

public class FollowUpMap : ClassMap<FollowUp>
{
    public FollowUpMap()
    {
        Table("followups");

        Id(x => x.Id).Column("id").GeneratedBy.Sequence("followups_id_seq");
        Map(x => x.LeadId).Column("lead_id").Not.Nullable();
        References(x => x.Lead).Column("lead_id").Not.Insert().Not.Update();
        Map(x => x.DataContato).Column("data_contato").Not.Nullable();
        Map(x => x.Motivo).Column("motivo").Length(100).Not.Nullable();
        Map(x => x.Observacao).Column("observacao").Length(255).Nullable();
        Map(x => x.CriadoEm).Column("criado_em").Not.Nullable();
    }
}
