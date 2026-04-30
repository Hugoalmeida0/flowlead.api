namespace FlowLead.Dominio.Leads.Entidades;

public class FollowUp
{
    protected FollowUp() { }

    public FollowUp(int leadId, DateTime dataContato, string motivo, string? observacao = null)
    {
        if (leadId <= 0) throw new ArgumentException("LeadId é obrigatório.", nameof(leadId));
        if (dataContato == default) throw new ArgumentException("DataContato inválida.", nameof(dataContato));
        if (string.IsNullOrWhiteSpace(motivo)) throw new ArgumentException("Motivo é obrigatório.", nameof(motivo));

        LeadId = leadId;
        DataContato = dataContato;
        Motivo = motivo;
        Observacao = observacao;
        CriadoEm = DateTime.UtcNow;
    }

    public virtual int Id { get; protected set; }
    public virtual int LeadId { get; protected set; }
    public virtual Lead? Lead { get; protected set; }
    public virtual DateTime DataContato { get; protected set; }
    public virtual string Motivo { get; protected set; } = string.Empty;
    public virtual string? Observacao { get; protected set; }
    public virtual DateTime CriadoEm { get; protected set; }

    public static FollowUp Criar(int leadId, DateTime dataContato, string motivo, string? observacao = null)
    {
        return new FollowUp(leadId, dataContato, motivo, observacao);
    }
}
