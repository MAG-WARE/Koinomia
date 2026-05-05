using Koinonia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koinonia.Infrastructure.Data.Configurations;

public class GrupoPessoaConfiguration : IEntityTypeConfiguration<GrupoPessoa>
{
    public void Configure(EntityTypeBuilder<GrupoPessoa> builder)
    {
        builder.HasKey(gp => new { gp.PessoaID, gp.GrupoID });

        builder.Property(gp => gp.Administrador).HasDefaultValue(false);
        builder.Property(gp => gp.DataEntrada).HasDefaultValueSql("now()");

        builder.HasOne(gp => gp.Pessoa)
            .WithMany(p => p.GruposPessoa)
            .HasForeignKey(gp => gp.PessoaID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(gp => gp.Grupo)
            .WithMany(g => g.Membros)
            .HasForeignKey(gp => gp.GrupoID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
