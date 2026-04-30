using FluentNHibernate.Mapping;
using FlowLead.Dominio.Leads.Entidades;
using FlowLead.Dominio.Leads.Enums;
using NHibernate.Type;

namespace FlowLead.Infra.Leads.Mapeamentos;

public class LeadHistoricoMap : ClassMap<LeadHistorico>
{
    public LeadHistoricoMap()
    {
        Table("lead_historico");

        Id(x => x.Id).Column("id").GeneratedBy.Sequence("lead_historico_id_seq");
        Map(x => x.LeadId).Column("lead_id").Not.Nullable();
        References(x => x.Lead).Column("lead_id").Not.Insert().Not.Update();
        Map(x => x.Tipo).Column("tipo").CustomType<EnumStringType<TipoHistoricoLead>>().Length(50).Not.Nullable();
        Map(x => x.Descricao).Column("descricao").CustomSqlType("text").Nullable();
        Map(x => x.Data).Column("data").Not.Nullable();
        Map(x => x.UsuarioId).Column("usuario_id").Nullable();
        References(x => x.Usuario).Column("usuario_id").Nullable().Not.Insert().Not.Update();
    }
}