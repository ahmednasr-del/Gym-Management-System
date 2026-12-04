using Gym_Management_System.Entities;
using Gym_Management_System.Entities.Enums;

namespace Gym_Management_System.ViewModels.Members
{
    public class MemberViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Gender { get; set; }
        
    }
}
