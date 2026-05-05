using Koinonia.Domain.Entities;
using Koinonia.Domain.Interfaces;
using Koinonia.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Koinonia.Infrastructure.Repositories;

public class PessoaRepositorio : RepositorioBase<Pessoa>, IPessoaRepositorio
{
    public PessoaRepositorio(KoinoniaDbContext context) : base(context) { }

    public async Task<Pessoa?> ObterPorEmailAsync(string email)
        => await _dbSet.FirstOrDefaultAsync(p => p.Email == email);

    public async Task<bool> EmailExisteAsync(string email)
        => await _dbSet.AnyAsync(p => p.Email == email);
}
