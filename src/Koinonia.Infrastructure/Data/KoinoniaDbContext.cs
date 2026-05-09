using Koinonia.Domain.Entities;
using Koinonia.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Koinonia.Infrastructure.Data;

public class KoinoniaDbContext : DbContext
{
    public KoinoniaDbContext(DbContextOptions<KoinoniaDbContext> options) : base(options) { }

    public DbSet<Pessoa> Pessoas => Set<Pessoa>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Grupo> Grupos => Set<Grupo>();
    public DbSet<GrupoPessoa> GruposPessoas => Set<GrupoPessoa>();
    public DbSet<Convite> Convites => Set<Convite>();
    public DbSet<GrupoToken> GruposTokens => Set<GrupoToken>();
    public DbSet<Notificacao> Notificacoes => Set<Notificacao>();
    public DbSet<Anotacao> Anotacoes => Set<Anotacao>();
    public DbSet<AnotacaoReacao> AnotacaoReacoes => Set<AnotacaoReacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new PessoaConfiguration());
        modelBuilder.ApplyConfiguration(new RefreshTokenConfiguration());
        modelBuilder.ApplyConfiguration(new GrupoConfiguration());
        modelBuilder.ApplyConfiguration(new GrupoPessoaConfiguration());
        modelBuilder.ApplyConfiguration(new ConviteConfiguration());
        modelBuilder.ApplyConfiguration(new GrupoTokenConfiguration());
        modelBuilder.ApplyConfiguration(new NotificacaoConfiguration());
        modelBuilder.ApplyConfiguration(new AnotacaoConfiguration());
        modelBuilder.ApplyConfiguration(new AnotacaoReacaoConfiguration());
    }
}
