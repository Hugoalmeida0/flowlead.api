namespace FlowLead.Dominio.Transacoes;

public interface IUnidadeDeTrabalho
{
    Task BeginTransaction(CancellationToken cancellationToken = default);
    Task CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
