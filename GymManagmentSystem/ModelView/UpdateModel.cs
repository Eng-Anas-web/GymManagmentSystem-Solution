using System.ComponentModel.DataAnnotations;
namespace GymManagmentSystem.ModelView
{
    public class UpdateModel
    {
        [Display(Name = "Plain")]
        public string PlainName { get; set; } = default!;

        [Required(ErrorMessage = "Description is requird")]
        [StringLength(200 , MinimumLength = 5  , ErrorMessage = "Description must be between 5 and 200  char")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage ="Durations is requird")]
        [Range(1 , 365 , ErrorMessage = "Durations must be between 1 and 365 days")]
        [Display(Name = "Durations (days)")]
        public int DurationDays { get; set; } = default!;

        [Required(ErrorMessage = "Price is Requird")]
        [Range(0.01 , 10000 , ErrorMessage ="Price must be greater than 0")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
    }
} 
