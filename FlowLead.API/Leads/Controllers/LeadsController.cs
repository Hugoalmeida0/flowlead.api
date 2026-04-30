using FlowLead.Aplicacao.Leads.DTOs;
using FlowLead.Aplicacao.Leads.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlowLead.API.Leads.Controllers;

[ApiController]
[Route("leads")]
public class LeadsController(LeadService leadService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CriarLead([FromBody] CriarLeadRequest request, CancellationToken cancellationToken)
    {
        var lead = await leadService.CriarLead(request, cancellationToken);
        return CreatedAtAction(nameof(ObterLeadPorId), new { id = lead.Id }, lead);
    }

    [HttpGet]
    public async Task<IActionResult> ListarLeads(
        [FromQuery] int? stageId,
        [FromQuery] string? origem,
        [FromQuery] DateTime? dataInicio,
        [FromQuery] DateTime? dataFim,
        [FromQuery] int? responsavelId,
        [FromQuery] bool? ativo,
        CancellationToken cancellationToken)
    {
        var leads = await leadService.ListarLeads(stageId, origem, dataInicio, dataFim, responsavelId, ativo, cancellationToken);
        return Ok(leads);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterLeadPorId([FromRoute] int id, CancellationToken cancellationToken)
    {
        try
        {
            var lead = await leadService.ObterLeadPorId(id, cancellationToken);
            return Ok(lead);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Lead não encontrado." });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> AtualizarLead(
        [FromRoute] int id,
        [FromBody] AtualizarLeadRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var lead = await leadService.AtualizarLead(id, request, cancellationToken);
            return Ok(lead);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Lead não encontrado." });
        }
    }

    [HttpPatch("{id:int}/mover")]
    public async Task<IActionResult> MoverLead(
        [FromRoute] int id,
        [FromBody] MoverLeadRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var lead = await leadService.MoverLead(id, request, cancellationToken);
            return Ok(lead);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> ExcluirLead([FromRoute] int id, CancellationToken cancellationToken)
    {
        try
        {
            await leadService.ExcluirLead(id, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Lead não encontrado." });
        }
    }

    [HttpGet("{id:int}/historico")]
    public async Task<IActionResult> ObterHistorico([FromRoute] int id, CancellationToken cancellationToken)
    {
        try
        {
            var historico = await leadService.ObterHistorico(id, cancellationToken);
            return Ok(historico);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Lead não encontrado." });
        }
    }

    [HttpPost("{id:int}/notas")]
    public async Task<IActionResult> CriarNota([FromRoute] int id, [FromBody] CriarNotaRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var nota = await leadService.CriarNota(id, request, cancellationToken);
            return CreatedAtAction(nameof(ObterHistorico), new { id }, nota);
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
}
