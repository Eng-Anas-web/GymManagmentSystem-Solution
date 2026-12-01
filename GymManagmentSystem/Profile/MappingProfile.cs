using AutoMapper;
using AutoMapper.Execution;
using GymManagement.Entities;
using GymManagement.ViewModels.Members;
using GymManagmentSystem.ModelView;

namespace GymManagement.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                    src.Address == null
                        ? string.Empty
                        : $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(d => d.PlanName, opt => opt.MapFrom(s =>
                    s.MemberSubscriptions
                        .OrderByDescending(ms => ms.StartDate)
                        .Select(ms => ms.Plain.Name)
                        .FirstOrDefault()))
                .ForMember(d => d.MembershipStartDate, opt => opt.MapFrom(s =>
                    s.MemberSubscriptions
                        .OrderByDescending(ms => ms.StartDate)
                        .Select(ms => ms.StartDate)
                        .FirstOrDefault()))
                .ForMember(d => d.MembershipEndDate, opt => opt.MapFrom(s =>
                    s.MemberSubscriptions
                        .OrderByDescending(ms => ms.StartDate)
                        .Select(ms => ms.EndDate)
                        .FirstOrDefault()))
                
                .ForMember(d => d.MembershipStatus, opt => opt.Ignore());
        }
    }
}