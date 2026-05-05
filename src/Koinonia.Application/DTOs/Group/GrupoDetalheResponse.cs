namespace Koinonia.Application.DTOs.Group;

public record GrupoDetalheResponse(
    Guid GrupoID,
    string Nome,
    string? Descricao,
    bool Publico,
    int CriadorID,
    string CriadorNome,
    DateTime DataCriacao,
    int TotalMembros,
    List<MembroResponse> Membros);
