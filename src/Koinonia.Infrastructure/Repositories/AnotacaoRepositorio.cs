using Koinonia.Domain.Entities;
using Koinonia.Domain.Interfaces;
using Koinonia.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Koinonia.Infrastructure.Repositories;

public class AnotacaoRepositorio : RepositorioBase<Anotacao>, IAnotacaoRepositorio
{
    public AnotacaoRepositorio(KoinoniaDbContext context) : base(context) { }

    public async Task<Anotacao?> ObterPorIdComReacoesAsync(Guid anotacaoId)
        => await _dbSet
            .Include(a => a.Autor)
            .Include(a => a.Grupo)
            .Include(a => a.Reacoes)
                .ThenInclude(r => r.Pessoa)
            .FirstOrDefaultAsync(a => a.AnotacaoID == anotacaoId);

    public async Task<IEnumerable<Anotacao>> ObterMinhasAnotacoesAsync(int autorId)
        => await _dbSet
            .Include(a => a.Grupo)
            .Include(a => a.Reacoes)
                .ThenInclude(r => r.Pessoa)
            .Where(a => a.AutorID == autorId)
            .OrderByDescending(a => a.DataCriacao)
            .ToListAsync();

    public async Task<IEnumerable<Anotacao>> ObterPorGrupoAsync(Guid grupoId)
        => await _dbSet
            .Include(a => a.Autor)
            .Include(a => a.Reacoes)
                .ThenInclude(r => r.Pessoa)
            .Where(a => a.GrupoID == grupoId && a.Publica)
            .OrderByDescending(a => a.DataCriacao)
            .ToListAsync();

    public async Task<IEnumerable<Anotacao>> ObterPorVersiculoAsync(
        int livroId, int capitulo, int versiculo, int pessoaId)
        => await _dbSet
            .Include(a => a.Autor)
            .Include(a => a.Grupo)
            .Include(a => a.Reacoes)
                .ThenInclude(r => r.Pessoa)
            .Where(a =>
                a.LivroId == livroId &&
                a.Capitulo == capitulo &&
                a.Versiculo == versiculo &&
                (
                    a.AutorID == pessoaId ||
                    (a.Publica && a.GrupoID != null &&
                        _context.GruposPessoas
                            .Any(gp => gp.GrupoID == a.GrupoID && gp.PessoaID == pessoaId))
                ))
            .OrderByDescending(a => a.DataCriacao)
            .ToListAsync();
}
