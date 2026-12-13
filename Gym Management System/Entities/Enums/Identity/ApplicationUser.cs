using Microsoft.AspNetCore.Identity;

namespace Gym_Management_System.Entities.Enums.Identity
{
    public class ApplicationUser :IdentityUser
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
    }
}
