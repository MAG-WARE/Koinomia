namespace Koinonia.Application.DTOs.Anotacao;

public record CriarAnotacaoRequest(
    int LivroId,
    int Capitulo,
    int Versiculo,
    string Texto,
    string VersiculoTexto,
    Guid? GrupoID,
    bool Publica
);
