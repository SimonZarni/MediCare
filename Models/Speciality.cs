using System.ComponentModel.DataAnnotations;

namespace MediCare.Models
{
    public class Specialty
    {
        [Key]
        public int SpecialtyID { get; set; }

        [Required(ErrorMessage = "Specialty name is required.")]
        [StringLength(100)]
        [Display(Name = "Specialty Name")]
        public string SpecialtyName { get; set; }
    }
}