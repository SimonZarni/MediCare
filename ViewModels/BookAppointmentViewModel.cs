using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MediCare.ViewModels
{
    public class BookAppointmentViewModel
    {
        // Properties to display doctor info
        public int DoctorID { get; set; }
        public string DoctorName { get; set; }
        public string Specialty { get; set; }
        public decimal ConsultationFee { get; set; }

        // Properties for the form fields
        [Display(Name = "Notes for the Doctor (Optional)")]
        [StringLength(500)]
        public string PatientNotes { get; set; }

        [Required(ErrorMessage = "Please select an available time slot.")]
        [Display(Name = "Available Time Slots")]
        public string SelectedSlot { get; set; } // Captures the selected DateTime as a string

        // Property to populate the dropdown menu
        public List<SelectListItem> AvailableSlots { get; set; }
    }
}