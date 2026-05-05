using Koinonia.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Koinonia.Infrastructure.Data.Configurations;

public class NotificacaoConfiguration : IEntityTypeConfiguration<Notificacao>
{
    public void Configure(EntityTypeBuilder<Notificacao> builder)
    {
        builder.HasKey(n => n.NotificacaoID);
        builder.Property(n => n.NotificacaoID).ValueGeneratedOnAdd();

        builder.Property(n => n.Tipo).IsRequired().HasMaxLength(50);
        builder.Property(n => n.Titulo).IsRequired().HasMaxLength(200);
        builder.Property(n => n.Mensagem).HasMaxLength(500);
        builder.Property(n => n.ReferenciaID).HasMaxLength(100);
        builder.Property(n => n.ReferenciaTipo).HasMaxLength(50);
        builder.Property(n => n.Lida).HasDefaultValue(false);
        builder.Property(n => n.DataCriacao).HasDefaultValueSql("now()");
    }
}
