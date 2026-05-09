using Koinonia.Domain.Entities;
using Koinonia.Domain.Enums;
using Koinonia.Domain.Interfaces;
using Koinonia.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Koinonia.Infrastructure.Repositories;

public class AnotacaoReacaoRepositorio : IAnotacaoReacaoRepositorio
{
    private readonly KoinoniaDbContext _context;

    public AnotacaoReacaoRepositorio(KoinoniaDbContext context)
    {
        _context = context;
    }

    public async Task<AnotacaoReacao?> ObterReacaoAsync(Guid anotacaoId, int pessoaId, TipoReacao tipo)
        => await _context.AnotacaoReacoes
            .FirstOrDefaultAsync(r =>
                r.AnotacaoID == anotacaoId &&
                r.PessoaID == pessoaId &&
                r.Tipo == tipo);

    public async Task AdicionarAsync(AnotacaoReacao reacao)
        => await _context.AnotacaoReacoes.AddAsync(reacao);

    public void Remover(AnotacaoReacao reacao)
        => _context.AnotacaoReacoes.Remove(reacao);
}
