using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCare.Models
{
    public class Appointment
    {
        [Key]
        public int AppointmentID { get; set; }

        [Required]
        public int PatientID { get; set; }

        [ForeignKey("PatientID")]
        public virtual Patient Patient { get; set; }

        [Required]
        public int DoctorID { get; set; }

        [ForeignKey("DoctorID")]
        public virtual Doctor Doctor { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [Display(Name = "Appointment Time")]
        public DateTime AppointmentDateTime { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Scheduled"; // e.g., Scheduled, Confirmed, Canceled, Completed

        [StringLength(500)]
        [Display(Name = "Notes for Doctor")]
        public string? PatientNotes { get; set; }

        public virtual ICollection<Payment> Payments { get; set; }
    }
}