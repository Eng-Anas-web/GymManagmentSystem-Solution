using AutoMapper;
using AutoMapper.Execution;
using GymManagmentSystem.Entities;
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
            CreateMap<Members, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            CreateMap<Members, MemberDatilsViewModel>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                    src.Address == null
                        ? string.Empty
                        : $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(d => d.PlainName, opt => opt.MapFrom(s =>
                    s.GetMemberShips
                        .OrderByDescending(ms => ms.StartDate)
                        .Select(ms => ms.Plain.Name)
                        .FirstOrDefault()))
                .ForMember(d => d.MemberShipStartDate, opt => opt.MapFrom(s =>
                    s.GetMemberShips
                        .OrderByDescending(ms => ms.StartDate)
                        .Select(ms => ms.StartDate)
                        .FirstOrDefault()))
                .ForMember(d => d.MemberShipEndDate, opt => opt.MapFrom(s =>
                    s.GetMemberShips
                        .OrderByDescending(ms => ms.StartDate)
                        .Select(ms => ms.EndDate)
                        .FirstOrDefault()))
                
                .ForMember(d => d.MemberShipStatus, opt => opt.Ignore());
        }
    }
}