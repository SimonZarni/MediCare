using System.ComponentModel.DataAnnotations;

namespace MediCare.Models
{
    public class Clinic
    {
        [Key]
        public int ClinicID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(250)]
        public string Address { get; set; }

        public virtual ICollection<Doctor> Doctors { get; set; }
    }
}