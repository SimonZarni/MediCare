using System.ComponentModel.DataAnnotations;

namespace MediCare.Validation
{
    public class FutureDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            // The validation check will pass if the value is null,
            // allowing the [Required] attribute to handle the null case.
            if (value == null)
            {
                return true;
            }

            // Cast the object to a DateTime.
            DateTime dateValue = (DateTime)value;

            // Check if the date is in the future.
            return dateValue > DateTime.Now;
        }
    }
}