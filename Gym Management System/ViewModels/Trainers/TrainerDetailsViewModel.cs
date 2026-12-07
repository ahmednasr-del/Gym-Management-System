namespace Gym_Management_System.ViewModels.Trainers
{
    public class TrainerDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        public string Specialty { get; set; } = null!;
        public string Address { get; set; } = null!;
        public DateTime HireDate { get; set; }
    }
}
