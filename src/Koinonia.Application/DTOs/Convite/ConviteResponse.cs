namespace Koinonia.Application.DTOs.Convite;

public record ConviteResponse(
    int ConviteID,
    Guid GrupoID,
    string GrupoNome,
    string ConvidadoPorNome,
    string ConvidadoEmail,
    string Status,
    DateTime DataCriacao,
    DateTime? DataResposta);
