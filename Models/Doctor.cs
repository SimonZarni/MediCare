using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCare.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorID { get; set; }

        [Required]
        public string UserID { get; set; } // Foreign Key to AspNetUsers table

        [ForeignKey("UserID")]
        public virtual IdentityUser User { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Display(Name = "Specialty")]
        public int SpecialtyID { get; set; }

        [ForeignKey("SpecialtyID")]
        public virtual Specialty Specialty { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        [Display(Name = "Consultation Fee")]
        [Range(0, 100000, ErrorMessage = "Fee must be a positive value.")]
        public decimal ConsultationFee { get; set; }

        public string? Biography { get; set; }

        [Required]
        public int ClinicID { get; set; }
        [ForeignKey("ClinicID")]
        public virtual Clinic Clinic { get; set; }
    }
}