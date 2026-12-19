using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ModelView
{
    public class LoginViewModel
    {

        [Required(ErrorMessage = "Email is requird")]
        [EmailAddress(ErrorMessage ="Enter a vaild Email")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Password is requird")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Display(Name = "Remmber me")]
        public bool RemmberMe { get; set; }
    }
}
