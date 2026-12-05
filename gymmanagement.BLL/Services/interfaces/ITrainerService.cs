
using gymmanagement.BLL.ViowModel.TrainerViewModels;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace gymmanagement.BLL.Services.interfaces
{
    public interface ITrainerServices
    {
        Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);

        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);

        Task<TrainerViewModel?> GetTrainerByIdAsync(int id, CancellationToken ct = default);

        Task<bool> UpdateTrainerAsync(int id, TrainerToUpdateViewModel model, CancellationToken ct);

        Task<bool> RemoveTrainerAsync(int id, CancellationToken ct);
    }
}
