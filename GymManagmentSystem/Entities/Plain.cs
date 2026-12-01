using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.Entities
{
    public class Plain:BaseEntity
    {
        public string Name { get; set; } = default!;
        
        public string Description { get; set; } = default!;
    
        public int DurationDays { get; set; } = default!;
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
        public ICollection<MemberShip> MemberShips { get; set; } = new HashSet<MemberShip>();


    }
}
