using FlowLead.Aplicacao.Leads.Commands;
using FlowLead.Aplicacao.Leads.DTOs;
using FlowLead.Aplicacao.Leads.Handlers;

namespace FlowLead.Aplicacao.Leads.Services;

public class LeadService(LeadCommandHandler commandHandler, LeadQueryHandler queryHandler)
{
    public async Task<LeadResponse> CriarLead(CriarLeadRequest request, CancellationToken cancellationToken = default)
    {
        return await commandHandler.CriarAsync(
            new CriarLeadCommand(request.Nome, request.Telefone, request.Email, request.StageId, request.Origem, request.ResponsavelId),
            cancellationToken);
    }

    public async Task<LeadResponse> AtualizarLead(int leadId, AtualizarLeadRequest request, CancellationToken cancellationToken = default)
    {
        return await commandHandler.AtualizarAsync(
            new AtualizarLeadCommand(leadId, request.Nome, request.Telefone, request.Email, request.Origem, request.ResponsavelId),
            cancellationToken);
    }

    public async Task<LeadResponse> MoverLead(int leadId, MoverLeadRequest request, CancellationToken cancellationToken = default)
    {
        return await commandHandler.MoverAsync(new MoverLeadCommand(leadId, request.StageId, request.UsuarioId), cancellationToken);
    }

    public async Task ExcluirLead(int leadId, CancellationToken cancellationToken = default)
    {
        await commandHandler.ExcluirAsync(new ExcluirLeadCommand(leadId), cancellationToken);
    }

    public async Task<LeadResponse> ObterLeadPorId(int leadId, CancellationToken cancellationToken = default)
    {
        return await queryHandler.ObterPorIdAsync(leadId, cancellationToken);
    }

    public async Task<IReadOnlyList<LeadResponse>> ListarLeads(
        int? stageId = null,
        string? origem = null,
        DateTime? dataInicio = null,
        DateTime? dataFim = null,
        int? responsavelId = null,
        bool? ativo = null,
        CancellationToken cancellationToken = default)
    {
        return await queryHandler.ListarAsync(
            new ListarLeadsQuery(stageId, origem, dataInicio, dataFim, responsavelId, ativo),
            cancellationToken);
    }

    public async Task<IReadOnlyList<LeadHistoricoResponse>> ObterHistorico(int leadId, CancellationToken cancellationToken = default)
    {
        return await queryHandler.ObterHistoricoAsync(leadId, cancellationToken);
    }

    public async Task<LeadHistoricoResponse> CriarNota(int leadId, CriarNotaRequest request, CancellationToken cancellationToken = default)
    {
        return await commandHandler.CriarNotaAsync(leadId, new CriarNotaCommand(leadId, request.Descricao, null), cancellationToken);
    }

    public async Task<PipelineResponse> ObterPipeline(CancellationToken cancellationToken = default)
    {
        return await queryHandler.ObterPipelineAsync(cancellationToken);
    }
}
