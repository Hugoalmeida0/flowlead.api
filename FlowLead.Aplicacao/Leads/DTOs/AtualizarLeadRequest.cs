namespace FlowLead.Aplicacao.Leads.DTOs;

public record AtualizarLeadRequest(
    string Nome,
    string? Telefone,
    string? Email,
    string? Origem,
    int? ResponsavelId);