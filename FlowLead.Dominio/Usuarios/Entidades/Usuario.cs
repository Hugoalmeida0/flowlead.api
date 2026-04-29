namespace FlowLead.Dominio.Usuarios.Entidades;

public class Usuario
{
    protected Usuario()
    {
    }

    public Usuario(string nome, string email, string senhaHash)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Nome é obrigatório.", nameof(nome));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email é obrigatório.", nameof(email));
        }

        if (string.IsNullOrWhiteSpace(senhaHash))
        {
            throw new ArgumentException("SenhaHash é obrigatória.", nameof(senhaHash));
        }

        Nome = nome;
        Email = email;
        SenhaHash = senhaHash;
        DataCriacao = DateTime.Now;
    }

    public virtual int Id { get; protected set; }
    public virtual string Nome { get; protected set; } = string.Empty;
    public virtual string Email { get; protected set; } = string.Empty;
    public virtual string SenhaHash { get; protected set; } = string.Empty;
    public virtual DateTime DataCriacao { get; protected set; }
}
