using FlowLead.Dominio.Leads.Enums;
using FlowLead.Dominio.Usuarios.Entidades;

namespace FlowLead.Dominio.Leads.Entidades;

public class Lead
{
    protected Lead()
    {
    }

    public Lead(int usuarioId, string nome, string telefone, string? email = null, string? descricao = null)
    {
        if (usuarioId <= 0)
        {
            throw new ArgumentException("UsuarioId é obrigatório.", nameof(usuarioId));
        }

        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Nome é obrigatório.", nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(telefone))
        {
            throw new ArgumentException("Telefone é obrigatório.", nameof(telefone));
        }

        UsuarioId = usuarioId;
        Nome = nome;
        Telefone = telefone;
        Email = email;
        Descricao = descricao;
        Status = StatusLead.NOVO;
        DataCriacao = DateTime.Now;
    }

    public virtual int Id { get; protected set; }
    public virtual int UsuarioId { get; protected set; }
    public virtual Usuario? Usuario { get; protected set; }
    public virtual string Nome { get; protected set; } = string.Empty;
    public virtual string Telefone { get; protected set; } = string.Empty;
    public virtual string? Email { get; protected set; }
    public virtual string? Descricao { get; protected set; }
    public virtual StatusLead Status { get; protected set; }
    public virtual DateTime DataCriacao { get; protected set; }

    public virtual void AlterarStatus(StatusLead novoStatus)
    {
        if (!Enum.IsDefined(typeof(StatusLead), novoStatus))
        {
            throw new ArgumentException("Status inválido.", nameof(novoStatus));
        }

        if (Status == novoStatus)
        {
            return;
        }

        Status = novoStatus;
    }
}
