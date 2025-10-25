using System.ComponentModel.DataAnnotations;

namespace MediCare.ViewModels
{
    public class FindDoctorViewModel
    {
        public int DoctorID { get; set; }

        [Display(Name = "Doctor Name")]
        public string FullName { get; set; }

        public string Specialty { get; set; }

        [Display(Name = "Fee")]
        [DisplayFormat(DataFormatString = "{0:C}")] // Formats as currency
        public decimal ConsultationFee { get; set; }
    }
}