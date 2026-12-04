
using gymmanagement.BLL.Services.interfaces;
using gymmanagement.BLL.ViowModel.TrainerViewModels;
using gymmanagement.DAL.Date.Models;
using gymmanagement.DAL.Repository.Interface;

namespace gymmanagement.BLL.Services.Classes
{
    public class TrainerServices : ITrainerServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGenericRepository<Trainer> _trainerRepository;

        public TrainerServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _trainerRepository = _unitOfWork.GenericRepository<Trainer>();
        }

        public async Task<bool> CreateTrainerAsync(
            CreateTrainerViewModel model,
            CancellationToken ct = default)
        {
            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct))
                return false;

            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct))
                return false;

            var entity = new Trainer()
            {
                Photo = model.Photo,
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Adress = new Adress
                {
                    BuildingNumber = model.BuildingNumber,
                    Street = model.Street,
                    City = model.City,
                    PostalCode = model.PostalCode ?? 0,
                    Country = model.Country ?? "Egypt"
                },
                Specialties = model.Specialties
            };

            _trainerRepository.Add(entity);

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(
            CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllyAsync(ct: ct);

            return trainers.Select(t => new TrainerViewModel()
            {
                Id = t.Id,
                Photo = t.Photo,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                DateOfBirth = t.DateOfBirth,
                Gender = t.Gender,
                Adress = t.Adress,
                Specialties = t.Specialties
            });
        }

        public async Task<TrainerViewModel?> GetTrainerByIdAsync(
            int id,
            CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);

            if (trainer is null)
                return null;

            return new TrainerViewModel()
            {
                Id = trainer.Id,
                Photo = trainer.Photo,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                DateOfBirth = trainer.DateOfBirth,
                Gender = trainer.Gender,
                Adress = trainer.Adress,
                Specialties = trainer.Specialties
            };
        }

        public async Task<bool> UpdateTrainerAsync(
            int id,
            TrainerToUpdateViewModel model,
            CancellationToken ct)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);

            if (trainer is null)
                return false;

            trainer.Photo = model.Photo;
            trainer.Name = model.Name;
            trainer.Email = model.Email;
            trainer.Phone = model.Phone;
            trainer.DateOfBirth = model.DateOfBirth;
            trainer.Gender = model.Gender;

            trainer.Adress = new Adress
            {
                BuildingNumber = model.BuildingNumber,
                Street = model.Street,
                City = model.City,
                PostalCode = model.PostalCode,
                Country = model.Country
            };

            trainer.Specialties = model.Specialties;

            _trainerRepository.Update(trainer);

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0;
        }

        public async Task<bool> RemoveTrainerAsync(int id, CancellationToken ct)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);

            if (trainer is null)
                return false;

            _trainerRepository.Delete(trainer);

            var result = await _unitOfWork.SaveChangesAsync(ct);

            return result > 0;
        }
    }
}
