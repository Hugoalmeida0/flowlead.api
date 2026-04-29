using FluentNHibernate.Mapping;
using FlowLead.Dominio.Orcamentos.Entidades;

namespace FlowLead.Infra.Orcamentos.Mapeamentos;

public class OrcamentoMap : ClassMap<Orcamento>
{
    public OrcamentoMap()
    {
        Table("orcamentos");

        Id(x => x.Id).Column("id").GeneratedBy.Sequence("orcamentos_id_seq");
        References(x => x.Usuario).Column("usuario_id").Not.Nullable();
        References(x => x.Lead).Column("lead_id").Not.Nullable();
        Map(x => x.ValorTotal).Column("valor_total").Not.Nullable();
        Map(x => x.Status).Column("status").Length(50).Not.Nullable();
        Map(x => x.DataCriacao).Column("data_criacao").Not.Nullable();
    }
}
