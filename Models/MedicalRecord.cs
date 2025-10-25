using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCare.Models
{
    public class MedicalRecord
    {
        [Key]
        public int RecordID { get; set; }

        [Required]
        public int AppointmentID { get; set; }
        [ForeignKey("AppointmentID")]
        public virtual Appointment Appointment { get; set; }

        [Required]
        public int PatientID { get; set; }
        [ForeignKey("PatientID")]
        public virtual Patient Patient { get; set; }

        [Required]
        public int DoctorID { get; set; }
        [ForeignKey("DoctorID")]
        public virtual Doctor Doctor { get; set; }

        [Display(Name = "Consultation Notes / Diagnosis")]
        public string? Diagnosis { get; set; }

        public string? Prescription { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;
    }
}