using FlowLead.Aplicacao.Leads.Commands;
using FlowLead.Aplicacao.Leads.DTOs;
using FlowLead.Dominio.Leads.Entidades;
using FlowLead.Dominio.Leads.Enums;
using FlowLead.Dominio.Leads.Repositorios;
using FlowLead.Dominio.Transacoes;

namespace FlowLead.Aplicacao.Leads.Handlers;

public class LeadCommandHandler(
    ILeadRepositorio leadRepositorio,
    IStageRepositorio stageRepositorio,
    ILeadHistoricoRepositorio leadHistoricoRepositorio,
    IUnidadeDeTrabalho unidadeDeTrabalho)
{
    public async Task<LeadResponse> CriarAsync(CriarLeadCommand command, CancellationToken cancellationToken = default)
    {
        await unidadeDeTrabalho.BeginTransaction(cancellationToken);
        try
        {
            var stageId = await ResolverStageInicialAsync(command.StageId, cancellationToken);
            var lead = new Lead(command.Nome, command.Telefone, command.Email, stageId, command.Origem, command.ResponsavelId);

            await leadRepositorio.Adicionar(lead, cancellationToken);
            await leadHistoricoRepositorio.Adicionar(
                LeadHistorico.Criar(lead.Id, TipoHistoricoLead.CRIADO, "Lead criado."),
                cancellationToken);

            await unidadeDeTrabalho.CommitAsync(cancellationToken);
            return await MontarRespostaAsync(lead, cancellationToken);
        }
        catch
        {
            await unidadeDeTrabalho.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<LeadResponse> AtualizarAsync(AtualizarLeadCommand command, CancellationToken cancellationToken = default)
    {
        await unidadeDeTrabalho.BeginTransaction(cancellationToken);
        try
        {
            var lead = await leadRepositorio.ObterPorId(command.LeadId, cancellationToken);
            if (lead is null)
            {
                throw new KeyNotFoundException("Lead não encontrado.");
            }

            if (!lead.Ativo)
            {
                throw new InvalidOperationException("Lead inativo.");
            }

            lead.Atualizar(command.Nome, command.Telefone, command.Email, command.Origem, command.ResponsavelId);

            await leadRepositorio.Atualizar(lead, cancellationToken);
            await leadHistoricoRepositorio.Adicionar(
                LeadHistorico.Criar(lead.Id, TipoHistoricoLead.ATUALIZADO, "Lead atualizado."),
                cancellationToken);

            await unidadeDeTrabalho.CommitAsync(cancellationToken);
            return await MontarRespostaAsync(lead, cancellationToken);
        }
        catch
        {
            await unidadeDeTrabalho.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<LeadResponse> MoverAsync(MoverLeadCommand command, CancellationToken cancellationToken = default)
    {
        await unidadeDeTrabalho.BeginTransaction(cancellationToken);
        try
        {
            var lead = await leadRepositorio.ObterPorId(command.LeadId, cancellationToken);
            if (lead is null)
            {
                throw new KeyNotFoundException("Lead não encontrado.");
            }

            if (!lead.Ativo)
            {
                throw new InvalidOperationException("Lead inativo.");
            }

            var stage = await stageRepositorio.ObterPorId(command.StageId, cancellationToken);
            if (stage is null)
            {
                throw new KeyNotFoundException("Stage não encontrado.");
            }

            lead.MoverPara(stage.Id);

            await leadRepositorio.Atualizar(lead, cancellationToken);
            await leadHistoricoRepositorio.Adicionar(
                LeadHistorico.Criar(
                    lead.Id,
                    TipoHistoricoLead.MOVIMENTADO,
                    $"Lead movido para {stage.Nome}.",
                    command.UsuarioId),
                cancellationToken);

            await unidadeDeTrabalho.CommitAsync(cancellationToken);
            return await MontarRespostaAsync(lead, cancellationToken);
        }
        catch
        {
            await unidadeDeTrabalho.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task ExcluirAsync(ExcluirLeadCommand command, CancellationToken cancellationToken = default)
    {
        await unidadeDeTrabalho.BeginTransaction(cancellationToken);
        try
        {
            var lead = await leadRepositorio.ObterPorId(command.LeadId, cancellationToken);
            if (lead is null)
            {
                throw new KeyNotFoundException("Lead não encontrado.");
            }

            if (!lead.Ativo)
            {
                await unidadeDeTrabalho.CommitAsync(cancellationToken);
                return;
            }

            lead.Desativar();

            await leadRepositorio.Atualizar(lead, cancellationToken);
            await leadHistoricoRepositorio.Adicionar(
                LeadHistorico.Criar(lead.Id, TipoHistoricoLead.EXCLUIDO, "Lead desativado."),
                cancellationToken);

            await unidadeDeTrabalho.CommitAsync(cancellationToken);
        }
        catch
        {
            await unidadeDeTrabalho.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task<int> ResolverStageInicialAsync(int? stageId, CancellationToken cancellationToken)
    {
        if (stageId.HasValue && stageId.Value > 0)
        {
            var stage = await stageRepositorio.ObterPorId(stageId.Value, cancellationToken);
            if (stage is null)
            {
                throw new KeyNotFoundException("Stage não encontrado.");
            }

            return stage.Id;
        }

        var stagePadrao = stageRepositorio.Consultar()
            .OrderBy(x => x.Ordem)
            .FirstOrDefault();

        if (stagePadrao is null)
        {
            throw new InvalidOperationException("Nenhuma stage cadastrada.");
        }

        return stagePadrao.Id;
    }

    public async Task<LeadHistoricoResponse> CriarNotaAsync(int leadId, CriarNotaCommand command, CancellationToken cancellationToken = default)
    {
        await unidadeDeTrabalho.BeginTransaction(cancellationToken);
        try
        {
            var lead = await leadRepositorio.ObterPorId(leadId, cancellationToken);
            if (lead is null)
            {
                throw new KeyNotFoundException("Lead não encontrado.");
            }

            if (!lead.Ativo)
            {
                throw new InvalidOperationException("Lead inativo.");
            }

            var nota = LeadHistorico.Criar(lead.Id, TipoHistoricoLead.NOTA, command.Descricao, command.UsuarioId);

            await leadHistoricoRepositorio.Adicionar(nota, cancellationToken);

            await unidadeDeTrabalho.CommitAsync(cancellationToken);
            return new LeadHistoricoResponse(
                nota.Id,
                nota.LeadId,
                nota.Tipo.ToString(),
                nota.Descricao,
                nota.Data,
                nota.UsuarioId);
        }
        catch
        {
            await unidadeDeTrabalho.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private async Task<LeadResponse> MontarRespostaAsync(Lead lead, CancellationToken cancellationToken)
    {
        var stage = await stageRepositorio.ObterPorId(lead.StageId, cancellationToken);

        return new LeadResponse(
            lead.Id,
            lead.Nome,
            lead.Telefone,
            lead.Email,
            lead.StageId,
            stage?.Nome,
            lead.Origem,
            lead.ResponsavelId,
            lead.DataCriacao,
            lead.DataAtualizacao,
            lead.Ativo);
    }
}

public class LeadQueryHandler(
    ILeadRepositorio leadRepositorio,
    IStageRepositorio stageRepositorio,
    ILeadHistoricoRepositorio leadHistoricoRepositorio)
{
    public async Task<LeadResponse> ObterPorIdAsync(int leadId, CancellationToken cancellationToken = default)
    {
        var lead = await leadRepositorio.ObterPorId(leadId, cancellationToken);
        if (lead is null)
        {
            throw new KeyNotFoundException("Lead não encontrado.");
        }

        return await MontarRespostaAsync(lead, cancellationToken);
    }

    public async Task<IReadOnlyList<LeadResponse>> ListarAsync(ListarLeadsQuery query, CancellationToken cancellationToken = default)
    {
        var consulta = leadRepositorio.Consultar();

        if (query.Ativo is null || query.Ativo == true)
        {
            consulta = consulta.Where(x => x.Ativo);
        }
        else
        {
            consulta = consulta.Where(x => !x.Ativo);
        }

        if (query.StageId.HasValue)
        {
            consulta = consulta.Where(x => x.StageId == query.StageId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.Origem))
        {
            consulta = consulta.Where(x => x.Origem == query.Origem);
        }

        if (query.ResponsavelId.HasValue)
        {
            consulta = consulta.Where(x => x.ResponsavelId == query.ResponsavelId.Value);
        }

        if (query.DataInicio.HasValue)
        {
            consulta = consulta.Where(x => x.DataCriacao >= query.DataInicio.Value);
        }

        if (query.DataFim.HasValue)
        {
            consulta = consulta.Where(x => x.DataCriacao <= query.DataFim.Value);
        }

        var leads = consulta
            .OrderByDescending(x => x.DataAtualizacao)
            .ToList();

        var stages = stageRepositorio.Consultar().ToList();
        var stagesPorId = stages.ToDictionary(x => x.Id, x => x.Nome);

        return leads.Select(lead => new LeadResponse(
            lead.Id,
            lead.Nome,
            lead.Telefone,
            lead.Email,
            lead.StageId,
            stagesPorId.TryGetValue(lead.StageId, out var nomeStage) ? nomeStage : null,
            lead.Origem,
            lead.ResponsavelId,
            lead.DataCriacao,
            lead.DataAtualizacao,
            lead.Ativo)).ToList();
    }

    public async Task<IReadOnlyList<LeadHistoricoResponse>> ObterHistoricoAsync(int leadId, CancellationToken cancellationToken = default)
    {
        var lead = await leadRepositorio.ObterPorId(leadId, cancellationToken);
        if (lead is null)
        {
            throw new KeyNotFoundException("Lead não encontrado.");
        }

        var historicos = leadHistoricoRepositorio.Consultar(x => x.LeadId == leadId)
            .OrderBy(x => x.Data)
            .ToList();

        return historicos.Select(historico => new LeadHistoricoResponse(
            historico.Id,
            historico.LeadId,
            historico.Tipo.ToString(),
            historico.Descricao,
            historico.Data,
            historico.UsuarioId)).ToList();
    }

    public async Task<PipelineResponse> ObterPipelineAsync(CancellationToken cancellationToken = default)
    {
        var stages = stageRepositorio.Consultar()
            .OrderBy(x => x.Ordem)
            .ToList();

        var leads = leadRepositorio.Consultar(x => x.Ativo)
            .OrderByDescending(x => x.DataAtualizacao)
            .ToList();

        var leadsPorStage = leads
            .GroupBy(x => x.StageId)
            .ToDictionary(g => g.Key, g => g.Select(MapearResumo).ToList());

        var pipeline = stages.Select(stage => new PipelineStageResponse(
            stage.Id,
            stage.Nome,
            stage.Ordem,
            leadsPorStage.TryGetValue(stage.Id, out var leadsStage)
                ? leadsStage
                : new List<LeadResumoResponse>())).ToList();

        return new PipelineResponse(pipeline);
    }

    private async Task<LeadResponse> MontarRespostaAsync(Lead lead, CancellationToken cancellationToken)
    {
        var stage = await stageRepositorio.ObterPorId(lead.StageId, cancellationToken);

        return new LeadResponse(
            lead.Id,
            lead.Nome,
            lead.Telefone,
            lead.Email,
            lead.StageId,
            stage?.Nome,
            lead.Origem,
            lead.ResponsavelId,
            lead.DataCriacao,
            lead.DataAtualizacao,
            lead.Ativo);
    }

    private static LeadResumoResponse MapearResumo(Lead lead)
    {
        return new LeadResumoResponse(
            lead.Id,
            lead.Nome,
            lead.Telefone,
            lead.Email,
            lead.Origem,
            lead.ResponsavelId,
            lead.DataCriacao,
            lead.DataAtualizacao);
    }
}