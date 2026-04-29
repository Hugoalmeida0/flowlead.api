using FluentNHibernate.Mapping;
using FlowLead.Dominio.Leads.Entidades;
using FlowLead.Dominio.Leads.Enums;
using NHibernate.Type;

namespace FlowLead.Infra.Leads.Mapeamentos;

public class LeadMap : ClassMap<Lead>
{
    public LeadMap()
    {
        Table("leads");

        Id(x => x.Id).Column("id").GeneratedBy.Sequence("leads_id_seq");
        Map(x => x.UsuarioId).Column("usuario_id").Not.Nullable();
        References(x => x.Usuario).Column("usuario_id").Not.Nullable().Not.Insert().Not.Update();
        Map(x => x.Nome).Column("nome").Length(150).Not.Nullable();
        Map(x => x.Telefone).Column("telefone").Length(20).Not.Nullable();
        Map(x => x.Email).Column("email").Length(150).Nullable();
        Map(x => x.Descricao).Column("descricao").CustomSqlType("text").Nullable();
        Map(x => x.Status).Column("status").CustomType<EnumStringType<StatusLead>>().Length(50).Not.Nullable();
        Map(x => x.DataCriacao).Column("data_criacao").Not.Nullable();
    }
}
