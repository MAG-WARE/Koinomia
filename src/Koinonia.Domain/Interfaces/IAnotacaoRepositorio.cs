using Koinonia.Domain.Entities;

namespace Koinonia.Domain.Interfaces;

public interface IAnotacaoRepositorio : IRepositorioBase<Anotacao>
{
    Task<Anotacao?> ObterPorIdComReacoesAsync(Guid anotacaoId);
    Task<IEnumerable<Anotacao>> ObterMinhasAnotacoesAsync(int autorId);
    Task<IEnumerable<Anotacao>> ObterPorGrupoAsync(Guid grupoId);
    Task<IEnumerable<Anotacao>> ObterPorVersiculoAsync(int livroId, int capitulo, int versiculo, int pessoaId);
}
