using AutoMapper;
using Gym_Management_System.Entities;
using Gym_Management_System.Repositories.Interfaces;
using Gym_Management_System.Services.Interfaces;
using Gym_Management_System.ViewModels.Trainers;
using System.Linq.Expressions;

namespace Gym_Management_System.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository, IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if(await _trainerRepository.AnyAsync(t=>t.Email == model.Email,ct))
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct))
                return false;

            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);
            if (!isOldEnough)
                return false;

            var trainer=_mapper.Map<Trainer>(model);

            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetAllAsync(ct);
            var viewModel = _mapper.Map<IEnumerable<TrainerViewModel>>(trainer);
            return viewModel;
        }

        public async Task<TrainerViewModel?> GetTrainerByIdAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefault(m => m.Id == id, ct: ct);

            if (trainer is null) return null;

            return _mapper.Map<TrainerViewModel>(trainer);
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefault(m => m.Id == id, ct: ct);

            if (trainer is null)
                return null;
            return _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerForEditAsync(int id, CancellationToken ct = default)
        {
           var trainer = await _trainerRepository.FirstOrDefault(m=>m.Id == id, ct: ct);
            if (trainer is null) return null;

            return _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public async Task<bool> RemoveTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefault(m => m.Id == id, tracking: true, ct: ct);

            if (trainer is null) return false;

            return await _trainerRepository.DeleteAsync(trainer,ct) > 0;
        }

        public async Task<bool> UpdateTrainerAsync(UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefault(m=>m.Id == model.Id,tracking:true, ct: ct);

            if (trainer is null) return false;

            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email && t.Id != model.Id, ct))
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone && t.Id != model.Id, ct))
                return false;

            _mapper.Map(model, trainer);

            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        
    }
}
