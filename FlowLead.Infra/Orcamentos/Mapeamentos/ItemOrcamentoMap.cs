using FluentNHibernate.Mapping;
using FlowLead.Dominio.Orcamentos.Entidades;

namespace FlowLead.Infra.Orcamentos.Mapeamentos;

public class ItemOrcamentoMap : ClassMap<ItemOrcamento>
{
    public ItemOrcamentoMap()
    {
        Table("itens_orcamento");

        Id(x => x.Id).Column("id").GeneratedBy.Sequence("itens_orcamento_id_seq");
        References(x => x.Orcamento).Column("orcamento_id").Not.Nullable();
        Map(x => x.Descricao).Column("descricao").Length(255).Not.Nullable();
        Map(x => x.Quantidade).Column("quantidade").Not.Nullable();
        Map(x => x.ValorUnitario).Column("valor_unitario").Not.Nullable();
        Map(x => x.ValorTotal).Column("valor_total").Not.Nullable();
    }
}
