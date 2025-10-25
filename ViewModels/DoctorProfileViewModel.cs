using System.ComponentModel.DataAnnotations;

namespace MediCare.ViewModels
{
    public class DoctorProfileViewModel
    {
        public int DoctorID { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [Display(Name = "Specialty")]
        public int SpecialtyID { get; set; }

        [Required]
        [Display(Name = "Consultation Fee")]
        [Range(0, 100000)]
        public decimal ConsultationFee { get; set; }

        [Display(Name = "Email (Cannot be changed)")]
        public string Email { get; set; }

        [StringLength(1000, ErrorMessage = "Biography cannot exceed 1000 characters.")]
        public string? Biography { get; set; }
    }
}