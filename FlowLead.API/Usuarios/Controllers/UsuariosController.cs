using FlowLead.Aplicacao.Usuarios.DTOs;
using FlowLead.Aplicacao.Usuarios.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlowLead.API.Usuarios.Controllers;

[ApiController]
[Route("usuarios")]
public class UsuariosController(UsuarioService usuarioService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CriarUsuario([FromBody] CriarUsuarioRequest request, CancellationToken cancellationToken)
    {
        var usuario = await usuarioService.CriarUsuario(request, cancellationToken);
        return Created(string.Empty, usuario);
    }
}
