using FlowLead.Aplicacao.Leads.DTOs;
using FlowLead.Aplicacao.Leads.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace FlowLead.API.Followups.Controllers;

[ApiController]
[Route("followups")]
public class FollowupsController(FollowUpService followUpService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarFollowUpRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var follow = await followUpService.CriarFollowUp(request, cancellationToken);
            return CreatedAtAction(nameof(Listar), new { id = follow.Id }, follow);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Lead não encontrado." });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] DateTime? data, CancellationToken cancellationToken)
    {
        var lista = await followUpService.ListarFollowUps(data, cancellationToken);
        return Ok(lista);
    }

    [HttpGet("/agenda")]
    public async Task<IActionResult> Agenda([FromQuery] DateTime? data, CancellationToken cancellationToken)
    {
        var agenda = await followUpService.ObterAgenda(data, cancellationToken);
        // Agrupar por data
        var grouped = agenda.GroupBy(a => a.DataContato.Date)
            .Select(g => new { data = g.Key.ToString("yyyy-MM-dd"), eventos = g.Select(e => new { e.LeadId, nome = e.Nome, e.Motivo }).ToList() })
            .ToList();

        return Ok(grouped);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remover([FromRoute] string id, CancellationToken cancellationToken)
    {
        // Endpoint deleta somente IDs numéricos de followups persistidos; se não suportado, retorna 501 para acionar fallback do frontend.
        if (!int.TryParse(id, out var intId))
        {
            return StatusCode(501);
        }

        // Tenta obter e retornar 501 (não implementado) para evitar mudanças inesperadas em produção.
        return StatusCode(501);
    }
}
