using System.ComponentModel.DataAnnotations;

namespace MediCare.ViewModels
{
    public class EditDoctorViewModel
    {
        [Required]
        public int DoctorID { get; set; } // Hidden field in the form

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Please select a specialty.")]
        [Display(Name = "Specialty")]
        public int SpecialtyID { get; set; }

        [Required]
        [Range(0, 100000)]
        [Display(Name = "Consultation Fee")]
        public decimal ConsultationFee { get; set; }

        // We include the email to display it, but make it read-only
        [EmailAddress]
        [Display(Name = "Email (Cannot be changed)")]
        public string Email { get; set; }

        // Add this property to BOTH view models
        [Required(ErrorMessage = "Please assign a clinic.")]
        [Display(Name = "Primary Clinic")]
        public int ClinicID { get; set; }
    }
}