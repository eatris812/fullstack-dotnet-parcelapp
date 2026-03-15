using System.Globalization;
using System.Windows.Controls;

namespace DekstopWPF.Views
{
    public class IntegerRangeValidationRule : ValidationRule
    {
        public int Min { get; set; }
        public int Max { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
            {
                return new ValidationResult(false, "The value cannot be empty.");
            }

            if (!int.TryParse(value.ToString(), out int result))
            {
                return new ValidationResult(false, "Enter an integer number.");
            }

            if (result < Min || result > Max)
            {
                return new ValidationResult(false, $"The value must be between {Min} and {Max}.");
            }

            return ValidationResult.ValidResult;
        }
    }

    public class DoubleRangeValidationRule : ValidationRule
    {
        public double Min { get; set; }
        public double Max { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
            {
                return new ValidationResult(false, "The value cannot be empty.");
            }

            if (!double.TryParse(value.ToString(), out double result))
            {
                return new ValidationResult(false, "Enter an integer number.");
            }

            if (result < Min || result > Max)
            {
                return new ValidationResult(false, $"The value must be between {Min} and {Max}.");
            }

            return ValidationResult.ValidResult;
        }
    }

    public class NameValidationRule : ValidationRule
    {
        public string Pattern { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return new ValidationResult(false, "The value cannot be empty.");
            }

            var name = value.ToString();
            if (name.Length < 3 || name.Length > 50)
            {
                return new ValidationResult(false, "The title should be between 3 and 50 characters.");
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(name, Pattern ?? "^[A-Za-z0-9\\s\\-]{3,50}$"))
            {
                return new ValidationResult(false, "The name can only contain letters, numbers, spaces and hyphens.");
            }

            return ValidationResult.ValidResult;
        }
    }

    public class EmailValidationRule : ValidationRule
    {
        public string Pattern { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return new ValidationResult(false, "Email cannot be blank.");
            }

            var email = value.ToString();
            if (!System.Text.RegularExpressions.Regex.IsMatch(email, Pattern ?? "^[a-zA-Z0-9.!#$%&'*+/=?^_{|}~-]+?.[a-zA-Z]{2,}$"))
            {
                return new ValidationResult(false, "Enter a valid email.");
            }

            return ValidationResult.ValidResult;
        }
    }
}