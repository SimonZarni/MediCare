using System.ComponentModel.DataAnnotations;

namespace MediCare.ViewModels
{
    public class LeaveFeedbackViewModel
    {
        public int AppointmentID { get; set; }
        public string DoctorName { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Please select a rating between 1 and 5.")]
        public int Rating { get; set; }

        [StringLength(1000)]
        public string Comments { get; set; }
    }
}