using System.Linq.Expressions;

namespace FlowLead.Dominio.Repositorios;

public interface IBaseRepositorio<T> where T : class
{
    Task Adicionar(T entidade, CancellationToken cancellationToken = default);
    Task Atualizar(T entidade, CancellationToken cancellationToken = default);
    Task<T?> ObterPorId(int id, CancellationToken cancellationToken = default);
    Task<IList<T>> Listar(CancellationToken cancellationToken = default);
    IQueryable<T> Consultar(Expression<Func<T, bool>>? filtro = null);
}
