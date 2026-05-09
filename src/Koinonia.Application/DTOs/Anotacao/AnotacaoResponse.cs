using Koinonia.Domain.Enums;

namespace Koinonia.Application.DTOs.Anotacao;

public record AnotacaoResponse(
    Guid AnotacaoID,
    int AutorID,
    string AutorNome,
    int LivroId,
    string LivroNome,
    int Capitulo,
    int Versiculo,
    string Texto,
    string VersiculoTexto,
    Guid? GrupoID,
    string? GrupoNome,
    bool Publica,
    IEnumerable<ReacaoResponse> Reacoes,
    DateTime DataCriacao,
    DateTime? DataAtualizacao
);

public record ReacaoResponse(
    int PessoaID,
    string Nome,
    TipoReacao Tipo
);
