using Koinonia.Domain.Entities;
using Koinonia.Domain.Interfaces;
using Koinonia.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Koinonia.Infrastructure.Repositories;

public class GrupoPessoaRepositorio : IGrupoPessoaRepositorio
{
    private readonly KoinoniaDbContext _context;

    public GrupoPessoaRepositorio(KoinoniaDbContext context)
    {
        _context = context;
    }

    public async Task<GrupoPessoa?> ObterAsync(int pessoaId, Guid grupoId)
        => await _context.GruposPessoas
            .FirstOrDefaultAsync(gp => gp.PessoaID == pessoaId && gp.GrupoID == grupoId);

    public async Task<IEnumerable<GrupoPessoa>> ObterMembrosPorGrupoAsync(Guid grupoId)
        => await _context.GruposPessoas
            .Include(gp => gp.Pessoa)
            .Where(gp => gp.GrupoID == grupoId)
            .OrderBy(gp => gp.DataEntrada)
            .ToListAsync();

    public async Task<bool> EhMembroAsync(int pessoaId, Guid grupoId)
        => await _context.GruposPessoas
            .AnyAsync(gp => gp.PessoaID == pessoaId && gp.GrupoID == grupoId);

    public async Task<bool> EhAdminAsync(int pessoaId, Guid grupoId)
        => await _context.GruposPessoas
            .AnyAsync(gp => gp.PessoaID == pessoaId && gp.GrupoID == grupoId && gp.Administrador);

    public async Task AdicionarAsync(GrupoPessoa grupoPessoa)
        => await _context.GruposPessoas.AddAsync(grupoPessoa);

    public void Remover(GrupoPessoa grupoPessoa)
        => _context.GruposPessoas.Remove(grupoPessoa);

    public async Task<int> ContarMembrosAsync(Guid grupoId)
        => await _context.GruposPessoas.CountAsync(gp => gp.GrupoID == grupoId);
}
