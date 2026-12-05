
using AutoMapper;
using gymmanagement.BLL.Common;
using gymmanagement.BLL.Services.interfaces;
using gymmanagement.BLL.ViowModel.SessionViewModel;
using gymmanagement.DAL.Date.Models;
using gymmanagement.DAL.Date.Models.Eunms;
using gymmanagement.DAL.Repository.Interface;
using System.Collections;

namespace gymmanagement.BLL.Services.Classes
{
    public class SessionServices : ISessionServices
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public SessionServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<Result> CreateSessionAsync(
            CreateSessionViewModel model,
            CancellationToken ct = default)
        {
            if (model.EndDate <= model.StartDate)
                return Result.Validation("End date must be after start date.");

            if (model.StartDate <= DateTime.Now)
                return Result.Validation("Start date must be in the future.");

            var trainer = await unitOfWork
                .GenericRepository<Trainer>()
                .GetByIdAsync(model.TrainerId, ct);

            if (trainer is null)
                return Result.NotFound("Trainer not found.");

            var category = await unitOfWork
                .GenericRepository<Category>()
                .GetByIdAsync(model.CategoryId, ct);

            if (category is null)
                return Result.NotFound("Category not found.");

            var isValidSpecialty = Enum.TryParse<Specialties>(
                category.CategoryName,
                true,
                out var categorySpecialty);

            if (!isValidSpecialty || trainer.Specialties != categorySpecialty)
                return Result.Validation(
                    "Cannot create this session for this trainer.");

            var session = mapper.Map<Session>(model);

            unitOfWork.GenericRepository<Session>().Add(session);

            var affectedRows = await unitOfWork.SaveChangesAsync(ct);

            return affectedRows > 0
                ? Result.Ok()
                : Result.Fail("Failed to create session.");
        }

        public async Task<IEnumerable<SessionViewModel>?> GetAllSessionAsync(
            CancellationToken ct)
        {
            var sessions = (await unitOfWork.SessionRepository
                .GetAllSessionsWithTrainerAndCategoryAsync(ct)).ToList();

            if (!sessions.Any())
                return null;

            var mappedSessions = mapper.Map<List<SessionViewModel>>(sessions);

            foreach (var session in mappedSessions)
            {
                var bookedSlots = await unitOfWork.SessionRepository
                    .GetCountOfBookedSlotsAsync(session.Id, ct);

                session.AvailableSlots = session.Capacity - bookedSlots;
            }

            return mappedSessions;
        }

        public async Task<SessionViewModel?> GetSessionByIdAsync(
            int sessionId,
            CancellationToken ct = default)
        {
            var session = await unitOfWork.SessionRepository
                .GetSessionByIdWithTrainerAndCategoryAsync(sessionId, ct);

            if (session is null)
                return null;

            var mappedSession = mapper.Map<SessionViewModel>(session);

            var bookedSlots = await unitOfWork.SessionRepository
                .GetCountOfBookedSlotsAsync(session.Id, ct);

            mappedSession.AvailableSlots = mappedSession.Capacity - bookedSlots;

            return mappedSession;
        }

        public async Task<UpdateSessionViewModel?> GetSessionForUpdateAsync(
            int sessionId,
            CancellationToken ct = default)
        {
            var session = await unitOfWork.SessionRepository
                .GetSessionByIdWithTrainerAndCategoryAsync(sessionId, ct);

            if (session is null)
                return null;

            return mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<Result> UpdateSessionAsync(
            UpdateSessionViewModel model,
            CancellationToken ct = default)
        {
            if (model.EndDate <= model.StartDate)
                return Result.Validation("End date must be after start date.");

            if (model.StartDate <= DateTime.Now)
                return Result.Validation("Start date must be in the future.");

            var session = await unitOfWork.SessionRepository
                .GetSessionByIdWithTrainerAndCategoryAsync(model.Id, ct);

            if (session is null)
                return Result.NotFound("Session not found.");

            var trainer = await unitOfWork
                .GenericRepository<Trainer>()
                .GetByIdAsync(model.TrainerId, ct);

            if (trainer is null)
                return Result.NotFound("Trainer not found.");

            var isValidSpecialty = Enum.TryParse<Specialties>(
                session.Category.CategoryName,
                true,
                out var categorySpecialty);

            if (!isValidSpecialty || trainer.Specialties != categorySpecialty)
                return Result.Validation(
                    "Cannot assign this trainer to this session.");

            session.Description = model.Description;
            session.StartDate = model.StartDate;
            session.EndDate = model.EndDate;
            session.TrainerId = model.TrainerId;

            unitOfWork.GenericRepository<Session>().Update(session);

            var affectedRows = await unitOfWork.SaveChangesAsync(ct);

            return affectedRows > 0
                ? Result.Ok()
                : Result.Fail("Failed to update session.");
        }

        public async Task<IEnumerable> GetTrainersForDropDownAsync(
            CancellationToken ct)
        {
            var trainers = await unitOfWork
                .GenericRepository<Trainer>()
                .GetAllyAsync(ct: ct);

            return mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }

        public async Task<IEnumerable> GetCategoriesForDropDownAsync(
            CancellationToken ct)
        {
            var categories = await unitOfWork
                .GenericRepository<Category>()
                .GetAllyAsync(ct: ct);

            return mapper.Map<List<CategorySelectViewModel>>(categories);
        }

        public async Task<Result> DeleteSessionAsync(
            int sessionId,
            CancellationToken ct = default)
        {
            var session = await unitOfWork
                .GenericRepository<Session>()
                .GetByIdAsync(sessionId, ct);

            if (session is null)
                return Result.NotFound("Session not found.");

            var bookedSlots = await unitOfWork.SessionRepository
                .GetCountOfBookedSlotsAsync(sessionId, ct);

            if (bookedSlots > 0)
                return Result.Validation(
                    "Cannot delete a session that has bookings.");

            unitOfWork.GenericRepository<Session>().Delete(session);

            var affectedRows = await unitOfWork.SaveChangesAsync(ct);

            return affectedRows > 0
                ? Result.Ok()
                : Result.Fail("Failed to delete session.");
        }

    }
}
