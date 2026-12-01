using GymManagmentSystem.Entities;
using GymManagmentSystem.Enum;

namespace GymManagmentSystem.ModelView
{
    public class MemberDatilsViewModel:MemberViewModel
    {
        public DateOnly DateOfBirth { get; set; } = default!;
        public Address Address { get; set; } = default!;
        public string? PlainName { get; set; };
        public string? MemberShipStatus { get; set; };
        public string? MemberShipStartDate { get; set; };
        public string? MemberShipEndDate { get; set; };
    }
}
