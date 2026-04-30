using FlowLead.Aplicacao.Leads.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlowLead.API.Leads.Controllers;

[ApiController]
[Route("pipeline")]
public class PipelineController(LeadService leadService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObterPipeline(CancellationToken cancellationToken)
    {
        var pipeline = await leadService.ObterPipeline(cancellationToken);
        return Ok(pipeline);
    }
}