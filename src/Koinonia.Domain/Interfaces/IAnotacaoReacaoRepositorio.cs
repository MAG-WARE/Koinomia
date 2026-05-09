using Koinonia.Domain.Entities;
using Koinonia.Domain.Enums;

namespace Koinonia.Domain.Interfaces;

public interface IAnotacaoReacaoRepositorio
{
    Task<AnotacaoReacao?> ObterReacaoAsync(Guid anotacaoId, int pessoaId, TipoReacao tipo);
    Task AdicionarAsync(AnotacaoReacao reacao);
    void Remover(AnotacaoReacao reacao);
}
