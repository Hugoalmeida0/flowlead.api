using FlowLead.Dominio.Leads.Enums;

namespace FlowLead.Aplicacao.Leads.DTOs;

public record LeadResponse(
    int Id,
    int UsuarioId,
    string Nome,
    string Telefone,
    string? Email,
    string? Descricao,
    StatusLead Status,
    DateTime DataCriacao);
