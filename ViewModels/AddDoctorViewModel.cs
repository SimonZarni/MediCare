using System.ComponentModel.DataAnnotations;

namespace MediCare.ViewModels
{
    public class AddDoctorViewModel
    {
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

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        // Add this property to BOTH view models
        [Required(ErrorMessage = "Please assign a clinic.")]
        [Display(Name = "Primary Clinic")]
        public int ClinicID { get; set; }
    }
}