using FlowLead.Aplicacao.Leads.DTOs;
using System.Linq;
using FlowLead.Dominio.Leads.Entidades;
using FlowLead.Dominio.Leads.Repositorios;
using FlowLead.Dominio.Transacoes;

namespace FlowLead.Aplicacao.Leads.Handlers;

public class FollowUpHandler(
    IFollowUpRepositorio followUpRepositorio,
    ILeadRepositorio leadRepositorio,
    IStageRepositorio stageRepositorio,
    IUnidadeDeTrabalho unidadeDeTrabalho)
{
    public async Task<FollowUpResponse> CriarAsync(CriarFollowUpRequest request, CancellationToken cancellationToken = default)
    {
        await unidadeDeTrabalho.BeginTransaction(cancellationToken);
        try
        {
            var lead = await leadRepositorio.ObterPorId(request.LeadId, cancellationToken);
            if (lead is null) throw new KeyNotFoundException("Lead não encontrado.");

            var stage = await stageRepositorio.ObterPorId(lead.StageId, cancellationToken);
            if (stage is null) throw new InvalidOperationException("Stage não encontrado.");

            var nomeStage = stage.Nome?.ToUpperInvariant();
            if (nomeStage == "FECHADO" || nomeStage == "RECUSADO")
            {
                throw new InvalidOperationException("Não é possível agendar follow-up para leads Fechado ou Recusado.");
            }

            var follow = FollowUp.Criar(request.LeadId, request.DataContato.ToUniversalTime(), request.Motivo, request.Observacao);
            await followUpRepositorio.Adicionar(follow, cancellationToken);

            // Atualizar ProximoContatoEm: pegar o mais próximo futuro
            var agora = DateTime.UtcNow;
            var proximo = followUpRepositorio.Consultar(f => f.LeadId == request.LeadId && f.DataContato >= agora)
                .OrderBy(f => f.DataContato)
                .Select(f => f.DataContato)
                .FirstOrDefault();

            lead.AtualizarProximoContato(proximo == default ? (DateTime?)null : proximo);
            await leadRepositorio.Atualizar(lead, cancellationToken);

            await unidadeDeTrabalho.CommitAsync(cancellationToken);

            return new FollowUpResponse(
                follow.Id,
                follow.LeadId,
                follow.DataContato.ToUniversalTime().ToString("o"),
                follow.Motivo,
                follow.Observacao,
                follow.CriadoEm.ToUniversalTime().ToString("o"));
        }
        catch
        {
            await unidadeDeTrabalho.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<IReadOnlyList<FollowUpResponse>> ListarAsync(DateTime? data = null, CancellationToken cancellationToken = default)
    {
        var consulta = followUpRepositorio.Consultar();
        if (data.HasValue)
        {
            var start = data.Value.Date;
            var end = start.AddDays(1);
            consulta = consulta.Where(f => f.DataContato >= start && f.DataContato < end).AsQueryable();
        }

        var lista = consulta.OrderBy(f => f.DataContato).ToList();

        return lista.Select(f => new FollowUpResponse(f.Id, f.LeadId, f.DataContato.ToUniversalTime().ToString("o"), f.Motivo, f.Observacao, f.CriadoEm.ToUniversalTime().ToString("o"))).ToList();
    }

    public async Task<IReadOnlyList<AgendaEventoResponse>> ObterAgenda(DateTime? data = null, CancellationToken cancellationToken = default)
    {
        var consulta = followUpRepositorio.Consultar();
        if (data.HasValue)
        {
            var start = data.Value.Date;
            var end = start.AddDays(1);
            consulta = consulta.Where(f => f.DataContato >= start && f.DataContato < end).AsQueryable();
        }

        var lista = consulta.OrderBy(f => f.DataContato).ToList();

        var leads = lista.Select(f => f.LeadId).Distinct().ToList();
        var leadsObjs = leadRepositorio.Consultar(l => leads.Contains(l.Id)).ToDictionary(l => l.Id, l => l.Nome);

        return lista.Select(f => new AgendaEventoResponse(f.LeadId, leadsObjs.TryGetValue(f.LeadId, out var nome) ? nome : string.Empty, f.Motivo, f.DataContato.ToUniversalTime().ToString("o"))).ToList();
    }
}
