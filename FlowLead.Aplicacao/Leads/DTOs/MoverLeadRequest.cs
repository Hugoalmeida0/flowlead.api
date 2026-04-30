namespace FlowLead.Aplicacao.Leads.DTOs;

public record MoverLeadRequest(int StageId, int? UsuarioId = null);