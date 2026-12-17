using AutoMapper;
using GymSystem_01.Entities;
using GymSystem_01.ViewModel.Member;
using GymSystem_01.ViewModel.MembershipViewModels;

namespace GymSystem_01.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            MembershipMap();
        }

        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.DateOfBirty, opt => opt.MapFrom(S => S.DateOfBirth))
                .ForMember(D => D.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    street = src.Street,
                    Country = src.City, 
                }));
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                 .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.street))
                 .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.Country));
            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.street = S.Street;
                    D.Address.Country = S.City;
                    D.UpdatedAt = DateTime.Now;
                });
        }

        private void MembershipMap()
        {
            CreateMap<Membership, MembershipViewModel>()
            .ForMember(D => D.MemberName, opt => opt.MapFrom(S => S.Member.Name))
            .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }

    }
}