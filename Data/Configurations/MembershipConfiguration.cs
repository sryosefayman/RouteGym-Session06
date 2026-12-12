using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RouteGym.Models;

namespace RouteGym.Data.Configurations;

public class MembershipConfiguration : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> builder)
    {
        builder.HasOne(ms => ms.Member)
               .WithMany(m => m.Memberships)
               .HasForeignKey(ms => ms.MemberId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ms => ms.Plan)
               .WithMany(p => p.Memberships)
               .HasForeignKey(ms => ms.PlanId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
