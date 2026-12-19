using Microsoft.AspNetCore.Identity;

namespace GymManagmentSystem.Entities.Identity
{

    
    public class ApplicationsUser:IdentityUser
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!; 
    }
}
