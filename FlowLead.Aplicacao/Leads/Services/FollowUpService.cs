using FlowLead.Aplicacao.Leads.DTOs;
using FlowLead.Aplicacao.Leads.Handlers;

namespace FlowLead.Aplicacao.Leads.Services;

public class FollowUpService(FollowUpHandler handler)
{
    public async Task<FollowUpResponse> CriarFollowUp(CriarFollowUpRequest request, CancellationToken cancellationToken = default)
    {
        return await handler.CriarAsync(request, cancellationToken);
    }

    public async Task<IReadOnlyList<FollowUpResponse>> ListarFollowUps(DateTime? data = null, CancellationToken cancellationToken = default)
    {
        return await handler.ListarAsync(data, cancellationToken);
    }

    public async Task<IReadOnlyList<AgendaEventoResponse>> ObterAgenda(DateTime? data = null, CancellationToken cancellationToken = default)
    {
        return await handler.ObterAgenda(data, cancellationToken);
    }
}
