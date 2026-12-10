namespace GymManagmentSystem.Entities
{
    public class Members:GymUser
    {
        public string? Photo { get; set; }
        public ICollection<MemberShip> MemberSubscriptions { get; set; } = new HashSet<MemberShip>();
    }
}
