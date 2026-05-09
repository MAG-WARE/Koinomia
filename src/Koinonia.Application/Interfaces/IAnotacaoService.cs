using Koinonia.Application.DTOs.Anotacao;
using Koinonia.Domain.Enums;

namespace Koinonia.Application.Interfaces;

public interface IAnotacaoService
{
    Task<AnotacaoResponse> CriarAsync(int autorId, CriarAnotacaoRequest request);
    Task<IEnumerable<AnotacaoResponse>> ObterMinhasAsync(int pessoaId);
    Task<IEnumerable<AnotacaoResponse>> ObterPorGrupoAsync(int pessoaId, Guid grupoId);
    Task<IEnumerable<AnotacaoResponse>> ObterPorVersiculoAsync(int pessoaId, int livroId, int capitulo, int versiculo);
    Task<AnotacaoResponse> AtualizarAsync(int pessoaId, Guid anotacaoId, AtualizarAnotacaoRequest request);
    Task DeletarAsync(int pessoaId, Guid anotacaoId);
    Task ToggleReacaoAsync(int pessoaId, Guid anotacaoId, TipoReacao tipo);
}
