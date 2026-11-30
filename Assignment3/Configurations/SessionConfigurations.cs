using Assignment3.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment3.Configurations
{
    public class SessionConfigurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(e => e.CreatedAt).HasDefaultValueSql("getdate()");
            builder.ToTable(T => {
                T.HasCheckConstraint("SessionCapacityConstraing", "Capacity between 1 and 25");
                T.HasCheckConstraint("SessionEndDateAfterStartDate", "EndDate > StartDate");
               });
            builder.HasOne(e => e.Trainer)
                .WithMany(e => e.Sessions)
                .HasForeignKey(e => e.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
