using Koinonia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koinonia.Infrastructure.Data.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.HasKey(rt => rt.RefreshTokenID);
        builder.Property(rt => rt.RefreshTokenID).ValueGeneratedOnAdd();

        builder.Property(rt => rt.Token).IsRequired();
        builder.Property(rt => rt.Revogado).HasDefaultValue(false);

        builder.HasIndex(rt => rt.Token).IsUnique();
    }
}
