using Assignment2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Assignment2.Configurations
{
    public class GymParticipantConfigurations<T> : IEntityTypeConfiguration<T> where T : GymParticipant
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(e => e.Name)
                .HasColumnType("varchar(50)");
            builder.Property(e => e.Phone)
                .HasColumnType("varchar(11)");
            builder.HasIndex(e => e.Email).IsUnique();
            builder.HasIndex(e => e.Phone).IsUnique();

            builder.ComplexProperty(e => e.Address);

            builder.ToTable(T =>
            {
                T.HasCheckConstraint("GymParticipantEmailCheck", "Email like '_%@_%._%'");
                T.HasCheckConstraint("GymParticipantPhoneCheck", "len(phone) = 11 and (phone like '010%' or phone like '011%' or phone like '012%' or phone like '015%')");
            });
        }
    }
}
