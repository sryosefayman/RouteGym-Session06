using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RouteGym.Models;

namespace RouteGym.Data.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.Property(m => m.Name).HasColumnType("varchar").HasMaxLength(50).IsRequired();
        builder.Property(m => m.Email).HasColumnType("varchar").HasMaxLength(100).IsRequired();
        builder.Property(m => m.Phone).HasColumnType("varchar").HasMaxLength(11).IsRequired();

        builder.HasIndex(m => m.Email).IsUnique();
        builder.HasIndex(m => m.Phone).IsUnique();

        builder.Property(m => m.JoinDate).HasDefaultValueSql("GETDATE()");

        builder.OwnsOne(m => m.Address, address =>
        {
            address.Property(a => a.Street).HasColumnType("varchar").HasMaxLength(100);
            address.Property(a => a.City).HasColumnType("varchar").HasMaxLength(50);
        });
    }
}
