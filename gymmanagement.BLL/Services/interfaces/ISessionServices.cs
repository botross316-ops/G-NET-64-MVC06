
using gymmanagement.BLL.Common;
using gymmanagement.BLL.ViowModel.SessionViewModel;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace gymmanagement.BLL.Services.interfaces
{
    public interface ISessionServices
    {
        Task<IEnumerable<SessionViewModel>?> GetAllSessionAsync(
            CancellationToken ct);

        Task<Result> CreateSessionAsync(
            CreateSessionViewModel model,
            CancellationToken ct = default);

        Task<SessionViewModel?> GetSessionByIdAsync(
            int sessionId,
            CancellationToken ct = default);

        Task<UpdateSessionViewModel?> GetSessionForUpdateAsync(
            int sessionId,
            CancellationToken ct = default);

        Task<Result> UpdateSessionAsync(
            UpdateSessionViewModel model,
            CancellationToken ct = default);

        Task<IEnumerable> GetTrainersForDropDownAsync(
            CancellationToken ct);

        Task<IEnumerable> GetCategoriesForDropDownAsync(
            CancellationToken ct);
        Task<Result> DeleteSessionAsync(
    int sessionId,
    CancellationToken ct = default);
    }
}
