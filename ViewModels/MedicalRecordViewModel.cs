using System.ComponentModel.DataAnnotations;

namespace MediCare.ViewModels
{
    public class MedicalRecordViewModel
    {
        [Display(Name = "Doctor")]
        public string DoctorName { get; set; }

        [Display(Name = "Appointment Date")]
        public DateTime AppointmentDate { get; set; }

        [Display(Name = "Consultation Notes / Diagnosis")]
        public string Diagnosis { get; set; }

        public string Prescription { get; set; }

        [Display(Name = "Payment Status")]
        public string PaymentStatus { get; set; }
    }
}