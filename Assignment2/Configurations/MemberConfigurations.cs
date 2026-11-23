using Assignment2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment2.Configurations
{
    public class MemberConfigurations :GymParticipantConfigurations<Member> ,IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(e => e.CreatedAt)
                .HasDefaultValueSql("getdate()")
                .HasColumnName("JoinDate");
            base.Configure(builder);
        }
    }
}
