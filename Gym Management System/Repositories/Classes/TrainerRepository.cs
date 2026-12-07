using Gym_Management_System.Context;
using Gym_Management_System.Entities;
using Gym_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_System.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        private GymDbContext _dbContext;
        public TrainerRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        
    }
}
