using FlowLead.Dominio.Leads.Enums;
using FlowLead.Dominio.Usuarios.Entidades;

namespace FlowLead.Dominio.Leads.Entidades;

public class Lead
{
    protected Lead()
    {
    }

    public Lead(
        string nome,
        string? telefone = null,
        string? email = null,
        int stageId = 0,
        string? origem = null,
        int? responsavelId = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Nome é obrigatório.", nameof(nome));
        }

        if (stageId <= 0)
        {
            throw new ArgumentException("StageId é obrigatório.", nameof(stageId));
        }

        if (responsavelId.HasValue && responsavelId <= 0)
        {
            throw new ArgumentException("ResponsavelId inválido.", nameof(responsavelId));
        }

        Nome = nome;
        Telefone = telefone;
        Email = email;
        StageId = stageId;
        Origem = origem;
        ResponsavelId = responsavelId;
        Ativo = true;
        DataCriacao = DateTime.UtcNow;
        DataAtualizacao = DataCriacao;
    }

    public virtual int Id { get; protected set; }
    public virtual int StageId { get; protected set; }
    public virtual Stage? Stage { get; protected set; }
    public virtual string Nome { get; protected set; } = string.Empty;
    public virtual string? Telefone { get; protected set; }
    public virtual string? Email { get; protected set; }
    public virtual string? Origem { get; protected set; }
    public virtual int? ResponsavelId { get; protected set; }
    public virtual Usuario? Responsavel { get; protected set; }
    public virtual DateTime DataCriacao { get; protected set; }
    public virtual DateTime DataAtualizacao { get; protected set; }
    public virtual DateTime? ProximoContatoEm { get; protected set; }
    public virtual bool Ativo { get; protected set; }

    public virtual void Atualizar(
        string nome,
        string? telefone,
        string? email,
        string? origem,
        int? responsavelId)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("Nome é obrigatório.", nameof(nome));
        }

        if (responsavelId.HasValue && responsavelId <= 0)
        {
            throw new ArgumentException("ResponsavelId inválido.", nameof(responsavelId));
        }

        Nome = nome;
        Telefone = telefone;
        Email = email;
        Origem = origem;
        ResponsavelId = responsavelId;
        AtualizarData();
    }

    public virtual void MoverPara(int stageId)
    {
        if (stageId <= 0)
        {
            throw new ArgumentException("StageId é obrigatório.", nameof(stageId));
        }

        if (!Ativo)
        {
            throw new InvalidOperationException("Não é possível mover um lead inativo.");
        }

        if (StageId == stageId)
        {
            return;
        }

        StageId = stageId;
        AtualizarData();
    }

    public virtual void Desativar()
    {
        if (!Ativo)
        {
            return;
        }

        Ativo = false;
        AtualizarData();
    }

    public virtual void AtualizarProximoContato(DateTime? proximoContato)
    {
        ProximoContatoEm = proximoContato;
        AtualizarData();
    }

    private void AtualizarData()
    {
        DataAtualizacao = DateTime.UtcNow;
    }
}
