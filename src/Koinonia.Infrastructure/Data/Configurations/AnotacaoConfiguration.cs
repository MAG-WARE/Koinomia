using Koinonia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koinonia.Infrastructure.Data.Configurations;

public class AnotacaoConfiguration : IEntityTypeConfiguration<Anotacao>
{
    public void Configure(EntityTypeBuilder<Anotacao> builder)
    {
        builder.HasKey(a => a.AnotacaoID);
        builder.Property(a => a.AnotacaoID).ValueGeneratedNever();

        builder.Property(a => a.Texto).IsRequired().HasMaxLength(1000);
        builder.Property(a => a.VersiculoTexto).IsRequired().HasMaxLength(2000);
        builder.Property(a => a.Publica).HasDefaultValue(false);
        builder.Property(a => a.DataCriacao).HasDefaultValueSql("now()");

        builder.HasIndex(a => new { a.LivroId, a.Capitulo, a.Versiculo });

        builder.HasOne(a => a.Autor)
            .WithMany()
            .HasForeignKey(a => a.AutorID)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Grupo)
            .WithMany()
            .HasForeignKey(a => a.GrupoID)
            .OnDelete(DeleteBehavior.SetNull)
            .IsRequired(false);

        builder.HasMany(a => a.Reacoes)
            .WithOne(r => r.Anotacao)
            .HasForeignKey(r => r.AnotacaoID)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
