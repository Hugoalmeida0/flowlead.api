using FluentNHibernate.Mapping;
using FlowLead.Dominio.Usuarios.Entidades;

namespace FlowLead.Infra.Usuarios.Mapeamentos;

public class UsuarioMap : ClassMap<Usuario>
{
    public UsuarioMap()
    {
        Table("usuarios");

        Id(x => x.Id).Column("id").GeneratedBy.Sequence("usuarios_id_seq");
        Map(x => x.Nome).Column("nome").Length(150).Not.Nullable();
        Map(x => x.Email).Column("email").Length(150).Not.Nullable().Unique();
        Map(x => x.SenhaHash).Column("senha_hash").Length(255).Not.Nullable();
        Map(x => x.DataCriacao).Column("data_criacao").Not.Nullable();
    }
}
