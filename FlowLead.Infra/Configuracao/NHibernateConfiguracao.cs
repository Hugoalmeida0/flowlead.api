using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using FlowLead.Infra.Usuarios.Mapeamentos;
using NHibernate;
using NHibernate.Dialect;
using NHibernate.Driver;

namespace FlowLead.Infra.Configuracao;

public class NHibernateConfiguracao
{
    public ISessionFactory CriarSessionFactory(string connectionString, bool mostrarSql = false)
    {
        var configuracaoBanco = PostgreSQLConfiguration.Standard
            .ConnectionString(connectionString)
            .Dialect<PostgreSQLDialect>()
            .Driver<NpgsqlDriver>()
            .FormatSql();

        if (mostrarSql)
        {
            configuracaoBanco.ShowSql();
        }

        return Fluently.Configure()
            .Database(configuracaoBanco)
            .Mappings(m => m.FluentMappings.AddFromAssemblyOf<UsuarioMap>())
            .BuildSessionFactory();
    }
}
