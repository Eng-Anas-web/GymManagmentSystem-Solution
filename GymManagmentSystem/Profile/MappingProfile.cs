using AutoMapper;
using AutoMapper.Execution;
using GymManagmentSystem.Entities;
using GymManagmentSystem.ModelView;

namespace GymManagmentSystem.Profiles
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            MapMembers();
            MapTrainer();
            MemberShip();
            Session();
        }

        //function Member
        private void MapMembers()
        {
            CreateMap<Members, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
            CreateMap<Members, MemberDatilsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.PlainName, opt => opt.MapFrom(src => src.MemberSubscriptions.Select(mp => mp.Plain.Name).FirstOrDefault()))
                .ForMember(dest => dest.MemberShipStartDate, opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.MemberShipEndDate, opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
                .ForMember(dest => dest.MemberShipStatus, opt => opt.Ignore());
            CreateMap<CreateMemberViewModel, Members>()
               .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
               {
                   BuildingNumber = src.BuildingNumber,
                   Street = src.Street,
                   City = src.City,
               }));
            CreateMap<Members, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap< UpdateMemberViewModel , Members>()
                .ForMember(dest => dest.Name , opt => opt.Ignore())
                .AfterMap((src , dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdatedAt = DateTime.Now;
                });

        }

        //function Trainer
        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.Special, opt => opt.MapFrom(src => src.Special.ToString()));
            CreateMap<Trainer, TrainerDetailsViewModel>()
                                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))

                .ForMember(dest => dest.HireDate , opt => opt.MapFrom(src => src.HireDate.ToShortDateString())) 
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));
            CreateMap<CreateTrainerViewModel , Trainer>()
                .ForMember(dest => dest.Address , opt => opt.MapFrom(src => new Address()
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street ,
                    City = src.City,
                }));

            CreateMap<Trainer, UpdateTrainerViewModel>()
               .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
               .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
               .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap<UpdateTrainerViewModel, Trainer>()
                            .ForMember(dest => dest.Name, opt => opt.Ignore())
                            .AfterMap((src, dest) =>
                            {
                                dest.Address.BuildingNumber = src.BuildingNumber;
                                dest.Address.City = src.City;
                                dest.Address.Street = src.Street;
                                dest.UpdatedAt = DateTime.Now;
                            });

        }

        //function MemberShip
        private void MemberShip()
        {
            CreateMap<MemberShip, MemberShipViewModel>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlainName, opt => opt.MapFrom(src => src.Plain.Name));
            CreateMap<Members, MemberSelectListViewModel>();
            CreateMap<Plain, PlanSelectListViewModel>();
        }

        //function Sessions
        private void Session()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.TrainerName,
                    opt => opt.MapFrom(src => src.Trainer.Name))
                .ForMember(dest => dest.Status,
                    opt => opt.MapFrom(src =>
                        DateTime.Now < src.StartDate ? "Upcoming" :
                        DateTime.Now <= src.EndDate ? "Ongoing" :
                        "Completed"));
        }
    }
}
