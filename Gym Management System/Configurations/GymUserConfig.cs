using Gym_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Management_System.Configurations
{
    public class GymUserConfig<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(x => x.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11);

            builder.ComplexProperty(x => x.Address);

            builder.HasIndex(x => x.Email).IsUnique();

            builder.ToTable( t =>
            {
                t.HasCheckConstraint("GymUser_EmailCheck", "Email like '_%@_%._%' ");
                t.HasCheckConstraint("GymUser_PhoneCheck", "LEN([Phone]) = 11 AND ([Phone] LIKE '010%' OR [Phone] LIKE '011%' OR [Phone] LIKE '012%' OR [Phone] LIKE '015%')");
            });
        }
    }
}
