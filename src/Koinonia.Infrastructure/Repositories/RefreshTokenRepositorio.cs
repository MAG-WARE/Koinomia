using Koinonia.Domain.Entities;
using Koinonia.Domain.Interfaces;
using Koinonia.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Koinonia.Infrastructure.Repositories;

public class RefreshTokenRepositorio : RepositorioBase<RefreshToken>, IRefreshTokenRepositorio
{
    public RefreshTokenRepositorio(KoinoniaDbContext context) : base(context) { }

    public async Task<RefreshToken?> ObterPorTokenAsync(string token)
        => await _dbSet.FirstOrDefaultAsync(rt => rt.Token == token);

    public async Task RevogarTokensDaPessoaAsync(int pessoaId)
    {
        var tokens = await _dbSet
            .Where(rt => rt.PessoaID == pessoaId && !rt.Revogado)
            .ToListAsync();

        foreach (var token in tokens)
            token.Revogado = true;
    }
}
