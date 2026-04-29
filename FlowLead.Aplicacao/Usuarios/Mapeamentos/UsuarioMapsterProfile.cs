using FlowLead.Aplicacao.Usuarios.DTOs;
using FlowLead.Dominio.Usuarios.Entidades;
using Mapster;

namespace FlowLead.Aplicacao.Usuarios.Mapeamentos;

public class UsuarioMapsterProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Usuario, UsuarioResponse>();
    }
}
