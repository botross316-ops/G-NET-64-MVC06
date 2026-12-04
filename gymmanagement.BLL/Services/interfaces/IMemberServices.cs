using gymmanagement.BLL.ViewModel.MemberViewModel;
using gymmanagement.BLL.ViowModel.MemberViewModel;
using gymmanagement.BLL.ViowModel.MemberViowModel;
using gymmanagement.DAL.Date.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.BLL.Services.interfaces
{
    public interface IMemberServices
    {
        Task<IEnumerable<MemberViewModel>>GetAllMembersAsync (CancellationToken ct = default);
        Task<bool>CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct = default);

        Task<MemberViewModel?> GetMemberByIdAsync (int id, CancellationToken ct = default);

        Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int id, CancellationToken ct = default);

        Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default);

        Task<bool>UpdateMemberDetailsAsync(int id,MemberToUpdateViewModel model,CancellationToken ct );

        Task<bool>RemoveMemberAsync(int memberId,CancellationToken ct );


    }
}
