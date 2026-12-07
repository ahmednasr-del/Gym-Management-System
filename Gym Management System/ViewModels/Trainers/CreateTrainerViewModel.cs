using Gym_Management_System.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace Gym_Management_System.ViewModels.Trainers
{
    public class CreateTrainerViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be a valid Egyptian number")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "Date of birth is required")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Specialty is required")]
        public Specialties Specialty { get; set; } 

        [Required(ErrorMessage = "Building number is required")]
        [Range(1, 9999, ErrorMessage = "Invalid building number")] 
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Letters, numbers and spaces only")]
        public string Street { get; set; } = null!;

        [Required(ErrorMessage = "City is required")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Letters, numbers and spaces only")]
        public string City { get; set; } = null!;
    }
}
