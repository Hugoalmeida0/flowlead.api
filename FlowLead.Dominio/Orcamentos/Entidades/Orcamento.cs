using FlowLead.Dominio.Leads.Entidades;
using FlowLead.Dominio.Usuarios.Entidades;

namespace FlowLead.Dominio.Orcamentos.Entidades;

public class Orcamento
{
    public virtual int Id { get; set; }
    public virtual int UsuarioId { get; set; }
    public virtual Usuario? Usuario { get; set; }
    public virtual int LeadId { get; set; }
    public virtual Lead? Lead { get; set; }
    public virtual decimal ValorTotal { get; set; }
    public virtual string Status { get; set; } = "EM_ABERTO";
    public virtual DateTime DataCriacao { get; set; } = DateTime.Now;
}
