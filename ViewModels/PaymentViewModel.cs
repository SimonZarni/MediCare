using System.ComponentModel.DataAnnotations;

namespace MediCare.ViewModels
{
    public class PaymentViewModel
    {
        [Required]
        public int AppointmentID { get; set; }

        public string DoctorName { get; set; }
        public DateTime AppointmentDateTime { get; set; }

        [Display(Name = "Consultation Fee")]
        [DisplayFormat(DataFormatString = "{0:C}")]
        public decimal ConsultationFee { get; set; }
    }
}