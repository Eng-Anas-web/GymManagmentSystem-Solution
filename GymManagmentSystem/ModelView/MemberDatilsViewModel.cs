using GymManagmentSystem.Entities;
using GymManagmentSystem.Enum;

namespace GymManagmentSystem.ModelView
{
    public class MemberDatilsViewModel:MemberViewModel
    {

        public string DateOfBirth { get; set; } = default!;
        public string Address { get; set; } = default!;

        public string? PlainName { get; set; }
        public string? MemberShipStatus { get; set; }
        public string? MemberShipStartDate { get; set; }
        public string? MemberShipEndDate { get; set; }

    }
}
