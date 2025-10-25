using System.ComponentModel.DataAnnotations;

namespace MediCare.ViewModels
{
    public class DoctorDetailsViewModel
    {
        public int DoctorID { get; set; }

        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        public string Specialty { get; set; }

        [Display(Name = "Consultation Fee")]
        [DisplayFormat(DataFormatString = "{0:C}")] // Formats as currency
        public decimal ConsultationFee { get; set; }

        public string Email { get; set; }
    }
}