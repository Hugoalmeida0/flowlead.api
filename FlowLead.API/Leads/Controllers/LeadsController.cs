using FlowLead.Aplicacao.Leads.DTOs;
using FlowLead.Aplicacao.Leads.Services;
using FlowLead.Dominio.Leads.Enums;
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
        return Created(string.Empty, lead);
    }

    [HttpGet]
    public async Task<IActionResult> ListarLeads(CancellationToken cancellationToken)
    {
        var leads = await leadService.ListarLeads(cancellationToken);
        return Ok(leads);
    }

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> AlterarStatus(
        [FromRoute] int id,
        [FromBody] AlterarStatusLeadRequest request,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<StatusLead>(request.Status, true, out var novoStatus) ||
            !Enum.IsDefined(typeof(StatusLead), novoStatus))
        {
            return BadRequest(new { message = "Status inválido." });
        }

        try
        {
            var lead = await leadService.AlterarStatusAsync(id, novoStatus, cancellationToken);
            return Ok(lead);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new { message = "Lead não encontrado." });
        }
    }
}
