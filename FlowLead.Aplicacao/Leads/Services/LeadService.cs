using FlowLead.Aplicacao.Leads.DTOs;
using FlowLead.Dominio.Leads.Entidades;
using FlowLead.Dominio.Leads.Enums;
using FlowLead.Dominio.Leads.Repositorios;
using FlowLead.Dominio.Transacoes;
using Mapster;

namespace FlowLead.Aplicacao.Leads.Services;

public class LeadService(ILeadRepositorio leadRepositorio, IUnidadeDeTrabalho unidadeDeTrabalho)
{
    public async Task<LeadResponse> CriarLead(CriarLeadRequest request, CancellationToken cancellationToken = default)
    {
        var lead = new Lead(request.UsuarioId, request.Nome, request.Telefone, request.Email, request.Descricao);

        await unidadeDeTrabalho.BeginTransaction(cancellationToken);
        try
        {
            await leadRepositorio.Adicionar(lead, cancellationToken);
            await unidadeDeTrabalho.CommitAsync(cancellationToken);
            return lead.Adapt<LeadResponse>();
        }
        catch
        {
            await unidadeDeTrabalho.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<IList<LeadResponse>> ListarLeads(CancellationToken cancellationToken = default)
    {
        var leads = await leadRepositorio.Listar(cancellationToken);
        return leads.Adapt<List<LeadResponse>>();
    }

    public async Task<LeadResponse> AlterarStatusAsync(
        int leadId,
        StatusLead novoStatus,
        CancellationToken cancellationToken = default)
    {
        await unidadeDeTrabalho.BeginTransaction(cancellationToken);
        try
        {
            var lead = await leadRepositorio.ObterPorId(leadId, cancellationToken);
            if (lead is null)
            {
                throw new KeyNotFoundException("Lead não encontrado.");
            }

            lead.AlterarStatus(novoStatus);

            await leadRepositorio.Atualizar(lead, cancellationToken);
            await unidadeDeTrabalho.CommitAsync(cancellationToken);

            return lead.Adapt<LeadResponse>();
        }
        catch
        {
            await unidadeDeTrabalho.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
