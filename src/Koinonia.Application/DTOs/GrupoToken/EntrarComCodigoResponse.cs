namespace Koinonia.Application.DTOs.GrupoToken;

public record EntrarComCodigoResponse(
    Guid GrupoID,
    string GrupoNome,
    string Mensagem);
