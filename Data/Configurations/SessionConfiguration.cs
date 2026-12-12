using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RouteGym.Models;

namespace RouteGym.Data.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.Property(s => s.Description).HasColumnType("varchar").HasMaxLength(200).IsRequired();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Session_Capacity", "[Capacity] BETWEEN 1 AND 25");
            t.HasCheckConstraint("CK_Session_EndAfterStart", "[EndDate] > [StartDate]");
        });

        builder.HasOne(s => s.Trainer)
               .WithMany(t => t.Sessions)
               .HasForeignKey(s => s.TrainerId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
