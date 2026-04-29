using FlowLead.Dominio.Transacoes;
using NHibernate;

namespace FlowLead.Infra.Configuracao;

public class UnidadeDeTrabalhoNHibernate(ISession sessao) : IUnidadeDeTrabalho
{
    private ITransaction? _transacao;

    public Task BeginTransaction(CancellationToken cancellationToken = default)
    {
        if (_transacao is { IsActive: true })
        {
            return Task.CompletedTask;
        }

        _transacao = sessao.BeginTransaction();
        return Task.CompletedTask;
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        if (_transacao is null || !_transacao.IsActive)
        {
            return;
        }

        await sessao.FlushAsync(cancellationToken);
        await _transacao.CommitAsync(cancellationToken);
        _transacao.Dispose();
        _transacao = null;
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_transacao is null || !_transacao.IsActive)
        {
            return;
        }

        await _transacao.RollbackAsync(cancellationToken);
        _transacao.Dispose();
        _transacao = null;
    }
}
