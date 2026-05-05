namespace Koinonia.Application.DTOs.GrupoToken;

public record GrupoTokenResponse(
    int GrupoTokenID,
    Guid GrupoID,
    string Codigo,
    DateTime DataCriacao,
    DateTime DataExpiracao,
    bool Ativo,
    int Usos,
    int? LimiteUsos);
