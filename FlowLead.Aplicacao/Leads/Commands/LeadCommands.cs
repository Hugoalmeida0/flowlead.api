namespace FlowLead.Aplicacao.Leads.Commands;

public record CriarLeadCommand(
    string Nome,
    string? Telefone,
    string? Email,
    int? StageId,
    string? Origem,
    int? ResponsavelId);

public record AtualizarLeadCommand(
    int LeadId,
    string Nome,
    string? Telefone,
    string? Email,
    string? Origem,
    int? ResponsavelId);

public record MoverLeadCommand(int LeadId, int StageId, int? UsuarioId);

public record ExcluirLeadCommand(int LeadId);

public record ListarLeadsQuery(
    int? StageId,
    string? Origem,
    DateTime? DataInicio,
    DateTime? DataFim,
    int? ResponsavelId,
    bool? Ativo);

public record ObterLeadPorIdQuery(int LeadId);

public record ObterHistoricoLeadQuery(int LeadId);

public record ObterPipelineQuery();