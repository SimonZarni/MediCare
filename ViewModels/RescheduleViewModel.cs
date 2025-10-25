using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MediCare.ViewModels
{
    public class RescheduleViewModel
    {
        public int AppointmentID { get; set; }

        [Display(Name = "Patient Name")]
        public string PatientName { get; set; }

        [Display(Name = "Current Appointment Time")]
        public DateTime CurrentAppointmentTime { get; set; }

        [Required(ErrorMessage = "Please select a new time slot.")]
        [Display(Name = "New Available Time Slots")]
        public string SelectedSlot { get; set; } // To capture the new selection

        public List<SelectListItem> AvailableSlots { get; set; } // To populate the dropdown
    }
}