using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym_Management_System.ViewModels.Sessions
{
    public class CreateSessionViewModel : SessionViewModel
    {
        public IEnumerable<SelectListItem> Trainers { get; set; }
          = new List<SelectListItem>();
    }
}
