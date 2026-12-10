using GymManagmentSystem.Enum;
using System.ComponentModel.DataAnnotations;

namespace GymManagmentSystem.ModelView
{
    public class CreateTrainerViewModel
    {

        [Required(ErrorMessage = "Name is Requird")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain latter and space")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Email is Requirs")]
        [StringLength(100, ErrorMessage = "Email cant be longer than 100 characters")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone number is requird")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be a valid Egyption mobile number")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; } = default!;

        [Required(ErrorMessage = "Date Of Birth is requird")]
        [DataType(DataType.Date)]
        [Display(Name = "Date Of Birth")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is requird")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Gender is requird")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Specialties is requird")]
        [EnumDataType(typeof(Special), ErrorMessage = "Specialties is requird")]
        public Special Special { get; set; }
        
        [Required(ErrorMessage = "Building number is requird")]
        [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000")]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "City is Requird")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 Charcters")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "city can only contain latters and space")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Street is requird")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Street must be between  2 and 150 charcters")]
        [RegularExpression(@"^[a-zA-z\s]+$", ErrorMessage = "Street can only letters , number , and spaces")]
        public string Street { get; set; } = default!;
    }
}
