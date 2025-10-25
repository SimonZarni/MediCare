using System.ComponentModel.DataAnnotations;

namespace MediCare.ViewModels
{
    public class PatientAppointmentViewModel
    {
        public int AppointmentID { get; set; }

        [Display(Name = "Doctor")]
        public string DoctorFullName { get; set; }

        public string Specialty { get; set; }

        [Display(Name = "Date & Time")]
        public DateTime AppointmentDateTime { get; set; }

        public string Status { get; set; }

        [Display(Name = "Payment")]
        public string PaymentStatus { get; set; }

        public bool HasFeedback { get; set; }
    }
}