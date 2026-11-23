using Assignment2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment2.Configurations
{
    public class TrainerConfigurations: GymParticipantConfigurations<Trainer> ,IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(e => e.CreatedAt).HasDefaultValueSql("getdate()");
            base.Configure(builder);
        }
    }
}
