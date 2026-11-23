using Assignment2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment2.Configurations
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(e => e.CreatedAt).HasDefaultValueSql("getdate()");
            builder.ToTable(e =>
            {
                e.HasCheckConstraint("PlanDurationCheck", "DurationDays between 1 and 365");
            }
            );
        }
    }
}
