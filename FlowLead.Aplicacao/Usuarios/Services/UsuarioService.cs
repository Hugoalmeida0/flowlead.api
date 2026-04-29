using FlowLead.Aplicacao.Usuarios.DTOs;
using FlowLead.Dominio.Transacoes;
using FlowLead.Dominio.Usuarios.Entidades;
using FlowLead.Dominio.Usuarios.Repositorios;
using Mapster;

namespace FlowLead.Aplicacao.Usuarios.Services;

public class UsuarioService(IUsuarioRepositorio usuarioRepositorio, IUnidadeDeTrabalho unidadeDeTrabalho)
{
    public async Task<UsuarioResponse> CriarUsuario(CriarUsuarioRequest request, CancellationToken cancellationToken = default)
    {
        var usuario = new Usuario(request.Nome, request.Email, request.SenhaHash);

        await unidadeDeTrabalho.BeginTransaction(cancellationToken);
        try
        {
            await usuarioRepositorio.Adicionar(usuario, cancellationToken);
            await unidadeDeTrabalho.CommitAsync(cancellationToken);

            return usuario.Adapt<UsuarioResponse>();
        }
        catch
        {
            await unidadeDeTrabalho.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
