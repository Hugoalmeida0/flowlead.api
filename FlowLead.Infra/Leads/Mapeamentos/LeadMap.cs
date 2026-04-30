using FluentNHibernate.Mapping;
using FlowLead.Dominio.Leads.Entidades;

namespace FlowLead.Infra.Leads.Mapeamentos;

public class LeadMap : ClassMap<Lead>
{
    public LeadMap()
    {
        Table("leads");

        Id(x => x.Id).Column("id").GeneratedBy.Sequence("leads_id_seq");
        Map(x => x.StageId).Column("stage_id").Not.Nullable();
        References(x => x.Stage).Column("stage_id").Not.Insert().Not.Update();
        Map(x => x.Nome).Column("nome").Length(150).Not.Nullable();
        Map(x => x.Telefone).Column("telefone").Length(20).Nullable();
        Map(x => x.Email).Column("email").Length(150).Nullable();
        Map(x => x.Origem).Column("origem").Length(100).Nullable();
        Map(x => x.ResponsavelId).Column("responsavel_id").Nullable();
        References(x => x.Responsavel).Column("responsavel_id").Nullable().Not.Insert().Not.Update();
        Map(x => x.DataCriacao).Column("data_criacao").Not.Nullable();
        Map(x => x.DataAtualizacao).Column("data_atualizacao").Not.Nullable();
        Map(x => x.ProximoContatoEm).Column("proximo_contato_em").Nullable();
        Map(x => x.Ativo).Column("ativo").Not.Nullable();
    }
}
