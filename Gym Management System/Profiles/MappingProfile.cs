using AutoMapper;
using Gym_Management_System.Entities;
using Gym_Management_System.ViewModels.Members;
using Gym_Management_System.ViewModels.Memberships;
using Gym_Management_System.ViewModels.Sessions;
using Gym_Management_System.ViewModels.Trainers;


namespace Gym_Management_System.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMemberships();
             MapTrainer();
           MapSession();
        }
        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
       .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.Memberships.Select(mp => mp.Plan.Name).FirstOrDefault()))
                .ForMember(d => d.MembershipStartDate,
                    o => o.MapFrom(s => s.Memberships.Any()
                        ? s.Memberships.First().StartDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipEndDate,
                    o => o.MapFrom(s => s.Memberships.Any()
                        ? s.Memberships.First().EndDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipStatus, o => o.Ignore());


            CreateMap<CreateMemberViewModel, Member>()
    .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
    {
        BuildingNumber = src.BuildingNumber,
        Street = src.Street,
        City = src.City
    }));


            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));


            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .AfterMap((src,dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdatedAt = DateTime.UtcNow;
                });



        }

        private void MapMemberships()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }

        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
            .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specialties.ToString()));

            CreateMap<Trainer, TrainerDetailsViewModel>()
    .ForMember(dest => dest.Specialty, opt => opt.MapFrom(src => src.Specialties.ToString()))
    .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
    .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
        $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
    .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.CreatedAt));

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }))
              .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specialty.ToString()));


            //GET
            CreateMap<Trainer, UpdateTrainerViewModel>()
    .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
    .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
    .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));


            //POST
            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdatedAt = DateTime.UtcNow;
                });

        }

        private void MapSession()
        {
            CreateMap<Session,SessionViewModel>()
                .ForMember(dest=>dest.TrainerName,opt=>opt.MapFrom(src=>src.Trainer.Name))
                .ForMember(dest => dest.Speciality, opt => opt.MapFrom(src => src.Trainer.Specialties.ToString()))
                .ForMember(dest => dest.StartTime, opt => opt.MapFrom(src => src.StartDate))
              .ForMember(dest => dest.EndTime, opt => opt.MapFrom(src => src.EndDate));

            CreateMap<CreateSessionViewModel, Session>()
                 .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.StartTime))
                 .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.EndTime));

        }
    }
}
