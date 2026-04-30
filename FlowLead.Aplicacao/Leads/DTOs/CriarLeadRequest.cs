namespace FlowLead.Aplicacao.Leads.DTOs;

public record CriarLeadRequest(
    string Nome,
    string? Telefone,
    string? Email,
    int? StageId,
    string? Origem,
    int? ResponsavelId);
