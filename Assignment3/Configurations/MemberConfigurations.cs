using Assignment3.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment3.Configurations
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
