using Koinonia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koinonia.Infrastructure.Data.Configurations;

public class AnotacaoReacaoConfiguration : IEntityTypeConfiguration<AnotacaoReacao>
{
    public void Configure(EntityTypeBuilder<AnotacaoReacao> builder)
    {
        builder.HasKey(r => r.AnotacaoReacaoID);

        builder.HasIndex(r => new { r.AnotacaoID, r.PessoaID, r.Tipo }).IsUnique();

        builder.Property(r => r.DataCriacao).HasDefaultValueSql("now()");

        builder.HasOne(r => r.Pessoa)
            .WithMany()
            .HasForeignKey(r => r.PessoaID)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
