using System.ComponentModel.DataAnnotations;

namespace MediCare.ViewModels
{
    public class PastAppointmentDetailsViewModel
    {
        public int AppointmentID { get; set; }

        [Display(Name = "Patient Name")]
        public string PatientFullName { get; set; }

        [Display(Name = "Appointment Date & Time")]
        public DateTime AppointmentDateTime { get; set; }

        [Display(Name = "Consultation Notes / Diagnosis")]
        public string Diagnosis { get; set; }

        public string Prescription { get; set; }

        [Display(Name = "Payment Status")]
        public string PaymentStatus { get; set; }
    }
}