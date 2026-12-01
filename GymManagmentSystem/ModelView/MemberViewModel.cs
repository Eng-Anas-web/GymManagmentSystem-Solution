using GymManagmentSystem.Enum;

namespace GymManagmentSystem.ModelView
{
    public class MemberViewModel
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Gender Gender { get; set; }
    }
}
