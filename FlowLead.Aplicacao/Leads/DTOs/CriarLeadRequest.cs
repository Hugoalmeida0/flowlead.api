namespace FlowLead.Aplicacao.Leads.DTOs;

public record CriarLeadRequest(int UsuarioId, string Nome, string Telefone, string? Email, string? Descricao);
