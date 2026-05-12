using System.ComponentModel.DataAnnotations;

namespace OnlineBookStoreApp.Validations
{
    public class PriceValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return new ValidationResult("Price is required.");
            }

            decimal price = Convert.ToDecimal(value);

            if (price <= 0)
            {
                return new ValidationResult("Price must be greater than 0.");
            }

            if (price > 10000)
            {
                return new ValidationResult("Price must not exceed 10000.");
            }

            return ValidationResult.Success;
        }
    }
}