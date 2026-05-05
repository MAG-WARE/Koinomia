using Koinonia.Domain.Entities;

namespace Koinonia.Domain.Interfaces;

public interface IGrupoPessoaRepositorio
{
    Task<GrupoPessoa?> ObterAsync(int pessoaId, Guid grupoId);
    Task<IEnumerable<GrupoPessoa>> ObterMembrosPorGrupoAsync(Guid grupoId);
    Task<bool> EhMembroAsync(int pessoaId, Guid grupoId);
    Task<bool> EhAdminAsync(int pessoaId, Guid grupoId);
    Task AdicionarAsync(GrupoPessoa grupoPessoa);
    void Remover(GrupoPessoa grupoPessoa);
    Task<int> ContarMembrosAsync(Guid grupoId);
}
