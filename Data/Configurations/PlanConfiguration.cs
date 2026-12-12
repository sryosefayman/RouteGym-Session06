using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RouteGym.Models;

namespace RouteGym.Data.Configurations;

public class PlanConfiguration : IEntityTypeConfiguration<Plan>
{
    public void Configure(EntityTypeBuilder<Plan> builder)
    {
        builder.Property(p => p.Name).HasColumnType("varchar").HasMaxLength(50).IsRequired();
        builder.Property(p => p.Description).HasColumnType("varchar").HasMaxLength(200).IsRequired();
        builder.Property(p => p.Price).HasColumnType("money");
        builder.Property(p => p.IsActive).HasDefaultValue(true);

        builder.ToTable(t => t.HasCheckConstraint("CK_Plan_DurationDays", "[DurationDays] BETWEEN 1 AND 365"));
    }
}
