using Koinonia.Domain.Entities;
using Koinonia.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koinonia.Infrastructure.Data.Configurations;

public class ConviteConfiguration : IEntityTypeConfiguration<Convite>
{
    public void Configure(EntityTypeBuilder<Convite> builder)
    {
        builder.HasKey(c => c.ConviteID);
        builder.Property(c => c.ConviteID).ValueGeneratedOnAdd();

        builder.Property(c => c.ConvidadoEmail).IsRequired().HasMaxLength(255);
        builder.Property(c => c.Status)
            .HasConversion<int>()
            .HasDefaultValue(StatusConvite.Pendente);
    }
}
