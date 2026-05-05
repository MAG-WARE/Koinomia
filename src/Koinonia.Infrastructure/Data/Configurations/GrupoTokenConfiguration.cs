using Koinonia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koinonia.Infrastructure.Data.Configurations;

public class GrupoTokenConfiguration : IEntityTypeConfiguration<GrupoToken>
{
    public void Configure(EntityTypeBuilder<GrupoToken> builder)
    {
        builder.HasKey(gt => gt.GrupoTokenID);
        builder.Property(gt => gt.GrupoTokenID).ValueGeneratedOnAdd();

        builder.Property(gt => gt.Codigo).IsRequired();
        builder.Property(gt => gt.Ativo).HasDefaultValue(true);
        builder.Property(gt => gt.Usos).HasDefaultValue(0);

        builder.HasIndex(gt => gt.Codigo).IsUnique();
    }
}
