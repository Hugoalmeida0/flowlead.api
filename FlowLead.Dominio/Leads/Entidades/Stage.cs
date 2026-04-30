namespace FlowLead.Dominio.Leads.Entidades;

public class Stage
{
    protected Stage()
    {
    }

    public Stage(string nome, int ordem)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Nome é obrigatório.", nameof(nome));
        }

        if (ordem <= 0)
        {
            throw new ArgumentException("Ordem é obrigatória.", nameof(ordem));
        }

        Nome = nome;
        Ordem = ordem;
    }

    public virtual int Id { get; protected set; }
    public virtual string Nome { get; protected set; } = string.Empty;
    public virtual int Ordem { get; protected set; }
}