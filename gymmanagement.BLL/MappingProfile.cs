using AutoMapper;
using gymmanagement.BLL.ViewModel.MemberViewModel;
using gymmanagement.BLL.ViowModel.MemberViewModel;
using gymmanagement.BLL.ViowModel.MemberViowModel;
using gymmanagement.DAL.Date.Models;
using gymmanagement.BLL.ViowModel.SessionViewModel;
 
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.BLL
{
    public class MappingProfile :Profile
    {

        public MappingProfile() 
        {
            CreateMap<Member, MemberViowModel>()

                   .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Adress.BuildingNumber}-{src.Adress.Street}-{src.Adress.City}"))
                   .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()));

            CreateMap<HealthRecord, HealthRecordViewModel>();

            CreateMap<Member, MemberToUpdateViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Adress.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Adress.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Adress.City))
                .ReverseMap()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.Photo, opt => opt.Ignore());

            CreateMap<CreateMemberViewModel, Member>()
                 .ForMember(dest => dest.Adress, opt => opt.MapFrom(src => new Adress()
                 {
                     BuildingNumber = src.BuildingNumber,
                     Street = src.Street,
                     City = src.City,
                 }))
                 .ForMember(dest => dest.healthRecord, opt => opt.MapFrom(src => src.HealthRecordViewModel));



            CreateMap<Session, UpdateSessionViewModel>();
            



            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Session, SessionViewModel>()
     .ForMember(dest => dest.TrainerName,
         opt => opt.MapFrom(src => src.Trainer.Name))
     .ForMember(dest => dest.CategoryName,
         opt => opt.MapFrom(src => src.Category.CategoryName))
     .ForMember(dest => dest.AvailableSlots, opt => opt.Ignore());

            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Category, CategorySelectViewModel>();

        }

    }
}
