using System.Linq.Expressions;
using FlowLead.Dominio.Repositorios;
using NHibernate;
using NHibernate.Linq;

namespace FlowLead.Infra.Repositorios;

public class BaseRepositorio<T>(ISession sessao) : IBaseRepositorio<T> where T : class
{

    public virtual async Task Adicionar(T entidade, CancellationToken cancellationToken = default)
    {
        await sessao.SaveAsync(entidade, cancellationToken);
    }

    public virtual async Task Atualizar(T entidade, CancellationToken cancellationToken = default)
    {
        await sessao.UpdateAsync(entidade, cancellationToken);
    }

    public virtual async Task<T?> ObterPorId(int id, CancellationToken cancellationToken = default)
    {
        return await sessao.GetAsync<T>(id, cancellationToken);
    }

    public virtual async Task<IList<T>> Listar(CancellationToken cancellationToken = default)
    {
        return await sessao.Query<T>().ToListAsync(cancellationToken);
    }

    public virtual IQueryable<T> Consultar(Expression<Func<T, bool>>? filtro = null)
    {
        var consulta = sessao.Query<T>();
        return filtro is null ? consulta : consulta.Where(filtro);
    }
}
