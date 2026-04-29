namespace FlowLead.Aplicacao.Usuarios.DTOs;

public record CriarUsuarioRequest(string Nome, string Email, string SenhaHash);
