using Koinonia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koinonia.Infrastructure.Data.Configurations;

public class PessoaConfiguration : IEntityTypeConfiguration<Pessoa>
{
    public void Configure(EntityTypeBuilder<Pessoa> builder)
    {
        builder.HasKey(p => p.PessoaID);
        builder.Property(p => p.PessoaID).ValueGeneratedOnAdd();

        builder.Property(p => p.Nome).IsRequired().HasMaxLength(150);
        builder.Property(p => p.Email).IsRequired().HasMaxLength(255);
        builder.Property(p => p.Senha).IsRequired();
        builder.Property(p => p.DataCriacao).HasDefaultValueSql("now()");

        builder.HasIndex(p => p.Email).IsUnique();

        builder.HasMany(p => p.RefreshTokens)
            .WithOne(rt => rt.Pessoa)
            .HasForeignKey(rt => rt.PessoaID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.GruposCriados)
            .WithOne(g => g.Criador)
            .HasForeignKey(g => g.CriadorID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.ConvitesEnviados)
            .WithOne(c => c.ConvidadoPor)
            .HasForeignKey(c => c.ConvidadoPorID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.TokensCriados)
            .WithOne(t => t.CriadoPor)
            .HasForeignKey(t => t.CriadoPorID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Notificacoes)
            .WithOne(n => n.Usuario)
            .HasForeignKey(n => n.UsuarioID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
