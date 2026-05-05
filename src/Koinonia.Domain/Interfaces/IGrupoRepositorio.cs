using Koinonia.Domain.Entities;

namespace Koinonia.Domain.Interfaces;

public interface IGrupoRepositorio : IRepositorioBase<Grupo>
{
    Task<Grupo?> ObterPorIdComMembrosAsync(Guid grupoId);
    Task<IEnumerable<Grupo>> ObterGruposDaPessoaAsync(int pessoaId);
}
