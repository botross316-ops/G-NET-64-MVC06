using AutoMapper;
using gymmanagement.BLL.Services.interfaces;
using gymmanagement.BLL.ViewModel.MemberViewModel;
using gymmanagement.BLL.ViowModel.MemberViewModel;
using gymmanagement.BLL.ViowModel.MemberViowModel;
using gymmanagement.DAL.Date.Models;
using gymmanagement.DAL.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.BLL.Services.Classes
{
    public class MemberServices : IMemberServices
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public MemberServices( IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public IGenericRepository<Member> MemberRepository { get; }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel member, CancellationToken ct = default)
        {
            // check Email
            var emailExist = await  unitOfWork.GenericRepository<Member>().AnyAsync(m => m.Email == member.Email, ct);

            var PhonelExist = await unitOfWork.GenericRepository<Member>().AnyAsync(m => m.Phone == member.Phone, ct);

            if (emailExist && PhonelExist) return false;

            var MemberEntity = mapper.Map <CreateMemberViewModel,Member>(member);
        

              unitOfWork.GenericRepository<Member>().Add(MemberEntity);
               var result= await unitOfWork.SaveChangesAsync(ct);
            return result > 0;
        }
        

        public async Task<IEnumerable<MemberViowModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var Member = await unitOfWork.GenericRepository<Member>().GetAllyAsync(ct:ct);

            if (!Member.Any()) return [];
            //List<MemberViowModel> memberViowModel = new List<MemberViowModel>(); 

            //foreach (var item in Member)
            //{

            //    var MemberViowModel = new MemberViowModel()
            //    {
            //        Id = Item.Id,
            //        Name = Item.Name,
            //        Email = Item.Email,
            //        Gender = Item.Gender.ToString(),
            //        Phone = Item.Phone,
            //        Photo = Item.Photo,

            //    };
            //    memberViowModel.Add(MemberViowModel);


            //}
            //return memberViowModel;

            var MemberViewModel = Member.Select(item => new MemberViowModel()
            {

                Id = item.Id,
                Name = item.Name,
                Email = item.Email,
                Gender = item.Gender.ToString(),
                Phone = item.Phone,
                Photo = item.Photo,

            });
            return MemberViewModel;


        }

        public async Task<MemberViowModel?> GetMemberByIdAsync(int id, CancellationToken ct = default)
        {
            var Member= await unitOfWork.GenericRepository<Member>().GetByIdAsync(id,ct);

            if (Member is null) return null;

            var Model = mapper.Map<MemberViowModel>(Member);
            {
              
            };
            //var Membership= await membershipRepository.GetAllyAsync();
            var ActiveMembership= await unitOfWork.GenericRepository<Membership>().FirstOrDefaultAsync(m=>m.MemberId==Member.Id&& m.EndDate>DateTime.Now);

            if (ActiveMembership is  not null)
            {

                var activePlan = await unitOfWork.GenericRepository<plan>().GetByIdAsync(ActiveMembership.PlanId, ct);
                Model.PlanName=activePlan?.Name;
                Model.MemberShipStartDate = ActiveMembership.CreateAt.ToString();
                Model.MemberShipEndDate = ActiveMembership.EndDate.ToString();


            }
            return Model;

        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int id, CancellationToken ct = default)
        {
            var record= await unitOfWork.GenericRepository<HealthRecord>().FirstOrDefaultAsync(x=>x.MemberId==id,ct:ct);

            if (record is null) return null;
            else

                return mapper.Map<HealthRecordViewModel>(record);
                
        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member= await unitOfWork.GenericRepository<Member>().GetByIdAsync(id, ct);
            if (member is null) return null;

            else return mapper.Map<MemberToUpdateViewModel>(member);
            
             

        }

        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct)
        {
            var member = await unitOfWork.GenericRepository<Member>().GetByIdAsync(memberId, ct);

            if (member is null) return false;

            var hasBooking = await unitOfWork.GenericRepository<Booking>().AnyAsync(b => b.MemberId == b.MemberId && b.Session.StartDate > DateTime.Now, ct);

            if (hasBooking) return false;

             unitOfWork.GenericRepository<Member>().Delete(member);
            var result= await unitOfWork.SaveChangesAsync();
            return result>0;
        }

        public async Task<bool> UpdateMemberDetailsAsync(int id, MemberToUpdateViewModel model, CancellationToken ct)
        {
           var member= await MemberRepository.GetByIdAsync( id, ct);
            if (member is null) return false;

            var emailExist= await unitOfWork.GenericRepository<Member>().AnyAsync(x=>x.Email == model.Email && x.Id !=id);
            var PhoneExist = await unitOfWork.GenericRepository<Member>().AnyAsync(x => x.Phone == model.Phone && x.Id != id);
            if(emailExist || PhoneExist) return false;
           

            mapper.Map<Member>( model);


            member.UpdateAt= DateTime.Now;

              unitOfWork.GenericRepository<Member>().Update(member);
            var result = await unitOfWork.SaveChangesAsync();
            return result > 0;


        }
    }
}
