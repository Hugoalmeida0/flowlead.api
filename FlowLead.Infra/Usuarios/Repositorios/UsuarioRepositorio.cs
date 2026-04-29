using FlowLead.Dominio.Usuarios.Entidades;
using FlowLead.Dominio.Usuarios.Repositorios;
using FlowLead.Infra.Repositorios;
using NHibernate;

namespace FlowLead.Infra.Usuarios.Repositorios;

public class UsuarioRepositorio(ISession sessao) : BaseRepositorio<Usuario>(sessao), IUsuarioRepositorio
{
}
