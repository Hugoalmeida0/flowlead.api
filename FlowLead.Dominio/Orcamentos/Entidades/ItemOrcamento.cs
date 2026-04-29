namespace FlowLead.Dominio.Orcamentos.Entidades;

public class ItemOrcamento
{
    public virtual int Id { get; set; }
    public virtual int OrcamentoId { get; set; }
    public virtual Orcamento? Orcamento { get; set; }
    public virtual string Descricao { get; set; } = string.Empty;
    public virtual int Quantidade { get; set; }
    public virtual decimal ValorUnitario { get; set; }
    public virtual decimal ValorTotal { get; set; }
}
