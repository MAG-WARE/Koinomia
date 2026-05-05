using Koinonia.Application.DTOs.Group;

namespace Koinonia.Application.Interfaces;

public interface IGrupoService
{
    Task<GrupoResponse> CriarAsync(int pessoaId, CriarGrupoRequest request);
    Task<IEnumerable<GrupoResponse>> ListarMeusGruposAsync(int pessoaId);
    Task<GrupoDetalheResponse> ObterPorIdAsync(int pessoaId, Guid grupoId);
    Task<GrupoResponse> AtualizarAsync(int pessoaId, Guid grupoId, AtualizarGrupoRequest request);
    Task DeletarAsync(int pessoaId, Guid grupoId);
    Task<IEnumerable<MembroResponse>> ListarMembrosAsync(int pessoaId, Guid grupoId);
    Task SairDoGrupoAsync(int pessoaId, Guid grupoId);
    Task RemoverMembroAsync(int adminId, Guid grupoId, int membroId);
}
