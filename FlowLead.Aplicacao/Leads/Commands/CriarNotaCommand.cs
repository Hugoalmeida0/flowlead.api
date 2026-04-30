namespace FlowLead.Aplicacao.Leads.Commands;

public record CriarNotaCommand(int LeadId, string Descricao, int? UsuarioId = null);
