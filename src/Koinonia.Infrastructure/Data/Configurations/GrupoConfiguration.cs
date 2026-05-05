using Koinonia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koinonia.Infrastructure.Data.Configurations;

public class GrupoConfiguration : IEntityTypeConfiguration<Grupo>
{
    public void Configure(EntityTypeBuilder<Grupo> builder)
    {
        builder.HasKey(g => g.GrupoID);
        builder.Property(g => g.GrupoID).ValueGeneratedNever();

        builder.Property(g => g.Nome).IsRequired().HasMaxLength(200);
        builder.Property(g => g.Descricao).HasMaxLength(500);
        builder.Property(g => g.Publico).HasDefaultValue(false);
        builder.Property(g => g.DataCriacao).HasDefaultValueSql("now()");

        builder.HasMany(g => g.Convites)
            .WithOne(c => c.Grupo)
            .HasForeignKey(c => c.GrupoID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(g => g.Tokens)
            .WithOne(t => t.Grupo)
            .HasForeignKey(t => t.GrupoID)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
