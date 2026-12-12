using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RouteGym.Models;

namespace RouteGym.Data.Configurations;

public class TrainerConfiguration : IEntityTypeConfiguration<Trainer>
{
    public void Configure(EntityTypeBuilder<Trainer> builder)
    {
        builder.Property(t => t.Name).HasColumnType("varchar").HasMaxLength(50).IsRequired();
        builder.Property(t => t.Email).HasColumnType("varchar").HasMaxLength(100).IsRequired();
        builder.Property(t => t.Phone).HasColumnType("varchar").HasMaxLength(11).IsRequired();

        builder.HasIndex(t => t.Email).IsUnique();
        builder.HasIndex(t => t.Phone).IsUnique();

        builder.Property(t => t.HireDate).HasDefaultValueSql("GETDATE()");

        builder.OwnsOne(t => t.Address, address =>
        {
            address.Property(a => a.Street).HasColumnType("varchar").HasMaxLength(100);
            address.Property(a => a.City).HasColumnType("varchar").HasMaxLength(50);
        });
    }
}
