using NHibernate;

namespace FlowLead.Infra.Configuracao;

public class GerenciadorSessaoNHibernate
{
    private readonly ISessionFactory _sessionFactory;

    public GerenciadorSessaoNHibernate(ISessionFactory sessionFactory)
    {
        _sessionFactory = sessionFactory;
    }

    public ISession AbrirSessao()
    {
        return _sessionFactory.OpenSession();
    }
}
