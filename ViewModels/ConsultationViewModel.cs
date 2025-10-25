using System.ComponentModel.DataAnnotations;

namespace MediCare.ViewModels
{
    public class ConsultationViewModel
    {
        public int AppointmentID { get; set; }
        public int? RecordID { get; set; } // Nullable, as it might not exist yet

        public string PatientName { get; set; }
        public DateTime AppointmentDateTime { get; set; }

        [Display(Name = "Consultation Notes / Diagnosis")]
        [StringLength(2000)]
        public string Diagnosis { get; set; }

        [StringLength(2000)]
        public string Prescription { get; set; }
    }
}