using FlowLead.Dominio.Leads.Enums;
using FlowLead.Dominio.Usuarios.Entidades;

namespace FlowLead.Dominio.Leads.Entidades;

public class LeadHistorico
{
    protected LeadHistorico()
    {
    }

    public LeadHistorico(int leadId, TipoHistoricoLead tipo, string descricao, int? usuarioId = null)
    {
        if (leadId <= 0)
        {
            throw new ArgumentException("LeadId é obrigatório.", nameof(leadId));
        }

        if (!Enum.IsDefined(typeof(TipoHistoricoLead), tipo))
        {
            throw new ArgumentException("Tipo inválido.", nameof(tipo));
        }

        LeadId = leadId;
        Tipo = tipo;
        Descricao = descricao;
        UsuarioId = usuarioId;
        Data = DateTime.UtcNow;
    }

    public virtual int Id { get; protected set; }
    public virtual int LeadId { get; protected set; }
    public virtual Lead? Lead { get; protected set; }
    public virtual TipoHistoricoLead Tipo { get; protected set; }
    public virtual string? Descricao { get; protected set; }
    public virtual DateTime Data { get; protected set; }
    public virtual int? UsuarioId { get; protected set; }
    public virtual Usuario? Usuario { get; protected set; }

    public static LeadHistorico Criar(int leadId, TipoHistoricoLead tipo, string descricao, int? usuarioId = null)
    {
        return new LeadHistorico(leadId, tipo, descricao, usuarioId);
    }
}