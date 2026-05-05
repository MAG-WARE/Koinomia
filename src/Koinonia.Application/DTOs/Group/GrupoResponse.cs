namespace Koinonia.Application.DTOs.Group;

public record GrupoResponse(
    Guid GrupoID,
    string Nome,
    string? Descricao,
    bool Publico,
    int CriadorID,
    DateTime DataCriacao,
    int TotalMembros);
