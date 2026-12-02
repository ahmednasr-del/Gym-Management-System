using Gym_Management_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Management_System.Configurations
{
    public class SessionConfig : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("getdate()");
            builder.HasOne(t=>t.Trainer).WithMany(S=>S.Sessions).HasForeignKey(t=>t.TrainerId).OnDelete(DeleteBehavior.Restrict);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint("SessionEndDateAfterStartDate", "EndDate > StartDate");
                t.HasCheckConstraint("SessionCapacityConstraint", "Capacity between 1 and 25");
            });
        }
    }
}
