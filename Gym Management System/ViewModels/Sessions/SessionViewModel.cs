using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Gym_Management_System.ViewModels.Sessions
{
    public class SessionViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200,MinimumLength = 5)]
        public string Description { get; set; } = string.Empty;

        
        public string? Speciality { get; set; }

        [Required]
        [Range(1,25)]
        public int Capacity { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        [Required]
        public int TrainerId { get; set; }

        public string? TrainerName { get; set; }

        public string Status
        {
            get
            {
                if (DateTime.Now < StartTime) return "Upcoming";
                if (DateTime.Now < EndTime) return "Ongoing";
                return "Completed";
            }
        }
        public string TimeRangeDisplay => $"{StartTime:hh:mm tt} - {EndTime:hh:mm tt}";
    }
}
