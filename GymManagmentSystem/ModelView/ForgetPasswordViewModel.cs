using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ModelView
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage ="Email is requird")]
        [EmailAddress(ErrorMessage ="Enter a vaild  Email ")]
        public string? Email { get; set; }
    }
}
