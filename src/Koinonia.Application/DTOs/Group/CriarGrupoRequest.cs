namespace Koinonia.Application.DTOs.Group;

public record CriarGrupoRequest(string Nome, string? Descricao, bool Publico);
