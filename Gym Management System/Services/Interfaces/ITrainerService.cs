using Gym_Management_System.Entities;
using Gym_Management_System.ViewModels.Trainers;

namespace Gym_Management_System.Services.Interfaces
{
    public interface ITrainerService
    {
        public Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);

        public Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id,CancellationToken ct = default); 
        
        public Task<bool> CreateTrainerAsync(CreateTrainerViewModel model,CancellationToken ct=default);

        public Task<bool> RemoveTrainerAsync(int id,CancellationToken ct);
        public Task<TrainerViewModel?> GetTrainerByIdAsync(int id, CancellationToken ct = default);
        Task<UpdateTrainerViewModel?> GetTrainerForEditAsync(int id, CancellationToken ct = default);
        public Task<bool> UpdateTrainerAsync(UpdateTrainerViewModel model, CancellationToken ct = default);
    }
}
