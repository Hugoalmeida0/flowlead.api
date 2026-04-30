using System.Text.Json.Serialization;

namespace FlowLead.Aplicacao.Leads.DTOs;

public record CriarFollowUpRequest(
    [property: JsonPropertyName("leadId")] int LeadId,
    [property: JsonPropertyName("data")] DateTime DataContato,
    [property: JsonPropertyName("motivo")] string Motivo,
    [property: JsonPropertyName("observacao")] string? Observacao
);

public record FollowUpResponse(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("leadId")] int LeadId,
    [property: JsonPropertyName("data")] DateTime DataContato,
    [property: JsonPropertyName("motivo")] string Motivo,
    [property: JsonPropertyName("observacao")] string? Observacao,
    [property: JsonPropertyName("criadoEm")] DateTime CriadoEm
);

public record AgendaEventoResponse(
    [property: JsonPropertyName("leadId")] int LeadId,
    [property: JsonPropertyName("nome")] string Nome,
    [property: JsonPropertyName("motivo")] string Motivo,
    [property: JsonPropertyName("data")] DateTime DataContato
);
