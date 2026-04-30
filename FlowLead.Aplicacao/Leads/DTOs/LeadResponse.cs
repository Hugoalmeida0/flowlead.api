namespace FlowLead.Aplicacao.Leads.DTOs;

public record LeadResponse(
    int Id,
    string Nome,
    string? Telefone,
    string? Email,
    int StageId,
    string? StageNome,
    string? Origem,
    int? ResponsavelId,
    DateTime DataCriacao,
    DateTime DataAtualizacao,
    bool Ativo);

public record LeadHistoricoResponse(
    int Id,
    int LeadId,
    string Tipo,
    string? Descricao,
    DateTime Data,
    int? UsuarioId);

public record LeadResumoResponse(
    int Id,
    string Nome,
    string? Telefone,
    string? Email,
    string? Origem,
    int? ResponsavelId,
    DateTime DataCriacao,
    DateTime DataAtualizacao);

public record PipelineStageResponse(
    int Id,
    string Nome,
    int Ordem,
    IReadOnlyList<LeadResumoResponse> Leads);

public record PipelineResponse(IReadOnlyList<PipelineStageResponse> Stages);
