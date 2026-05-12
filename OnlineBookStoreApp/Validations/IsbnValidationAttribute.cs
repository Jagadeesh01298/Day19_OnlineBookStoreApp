using System.ComponentModel.DataAnnotations;

namespace OnlineBookStoreApp.Validations
{
    public class IsbnValidationAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            string? isbn = value as string;

            if (string.IsNullOrWhiteSpace(isbn))
            {
                return new ValidationResult("ISBN is required.");
            }

            isbn = isbn.Replace("-", "").Replace(" ", "");

            if (isbn.Length != 10 && isbn.Length != 13)
            {
                return new ValidationResult("ISBN must be 10 or 13 digits.");
            }

            if (!isbn.All(char.IsDigit))
            {
                return new ValidationResult("ISBN must contain only numbers.");
            }

            return ValidationResult.Success;
        }
    }
}
