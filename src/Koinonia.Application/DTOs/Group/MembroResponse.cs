namespace Koinonia.Application.DTOs.Group;

public record MembroResponse(
    int PessoaID,
    string Nome,
    string Email,
    bool Administrador,
    DateTime DataEntrada);
