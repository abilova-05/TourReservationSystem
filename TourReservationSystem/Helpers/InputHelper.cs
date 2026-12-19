using System.Globalization;
using System.Text;

namespace TourReservationSystem.Helpers
{
    public static class InputHelper
    {
        private static void ShowPrompt(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write(message);
            Console.ResetColor();
        }

        private static void ShowValidationError(string message)
        {
            ConsoleHelper.ShowError(message);
            Console.WriteLine();
        }

        // ESC AND PASSWORD SUPPORT
        public static string ReadCancelableString(
            string message,
            bool isPassword = false)
        {
            ShowPrompt(message);

            var input = new StringBuilder();

            while (true)
            {
                var key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Escape)
                {
                    Console.WriteLine();
                    throw new OperationCanceledException();
                }

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();

                    return isPassword
                        ? input.ToString()
                        : input.ToString().Trim();
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (input.Length > 0)
                    {
                        input.Length--;
                        Console.Write("\b \b");
                    }

                    continue;
                }

                if (!char.IsControl(key.KeyChar))
                {
                    input.Append(key.KeyChar);

                    Console.Write(
                        isPassword ? '*' : key.KeyChar);
                }
            }
        }

        // REQUIRED STRING
        public static string ReadString(string message)
        {
            while (true)
            {
                string value = ReadCancelableString(message);

                if (!string.IsNullOrWhiteSpace(value))
                    return value;

                ShowValidationError(
                    "This field cannot be empty.");
            }
        }

        // REQUIRED STRING WITH LENGTH LIMIT
        public static string ReadRequiredString(
            string message,
            string fieldName,
            int maxLength = 100)
        {
            return ReadValidatedString(message, value =>
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception(
                        $"{fieldName} is required.");

                if (value.Length > maxLength)
                    throw new Exception(
                        $"{fieldName} cannot exceed " +
                        $"{maxLength} characters.");
            });
        }

        // OPTIONAL STRING
        public static string? ReadOptionalString(
            string message)
        {
            string value = ReadCancelableString(message);

            return string.IsNullOrWhiteSpace(value)
                ? null
                : value;
        }

        // CUSTOM STRING VALIDATION
        public static string ReadValidatedString(
            string message,
            Action<string> validate,
            bool isPassword = false)
        {
            while (true)
            {
                string value = ReadCancelableString(
                    message, isPassword);

                try
                {
                    validate(value);
                    return value;
                }
                catch (Exception ex)
                    when (ex is not OperationCanceledException)
                {
                    ShowValidationError(ex.Message);
                }
            }
        }

        // INTEGER
        public static int ReadInt(string message)
        {
            while (true)
            {
                string input = ReadCancelableString(message);

                if (int.TryParse(input, out int value))
                    return value;

                ShowValidationError(
                    "Please enter a valid integer.");
            }
        }

        // POSITIVE INTEGER
        public static int ReadPositiveInt(string message)
        {
            while (true)
            {
                int value = ReadInt(message);

                if (value > 0)
                    return value;

                ShowValidationError(
                    "Value must be greater than zero.");
            }
        }

        // INTEGER WITH RANGE
        public static int ReadIntInRange(
            string message,
            int min,
            int max)
        {
            while (true)
            {
                int value = ReadInt(message);

                if (value >= min && value <= max)
                    return value;

                ShowValidationError(
                    $"Please enter a number between {min} and {max}.");
            }
        }

        // DECIMAL
        public static decimal ReadDecimal(string message)
        {
            while (true)
            {
                string input = ReadCancelableString(message);

                if (TryParseDecimal(input, out decimal value))
                    return value;

                ShowValidationError(
                    "Please enter a valid number.");
            }
        }

        // POSITIVE DECIMAL
        public static decimal ReadPositiveDecimal(
            string message)
        {
            while (true)
            {
                decimal value = ReadDecimal(message);

                if (value > 0)
                    return value;

                ShowValidationError(
                    "Value must be greater than zero.");
            }
        }

        // DECIMAL FORMAT
        private static bool TryParseDecimal(
            string input,
            out decimal value)
        {
            input = input.Trim().Replace(',', '.');

            return decimal.TryParse(
                input,
                NumberStyles.AllowLeadingSign |
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out value);
        }

        // DATE
        public static DateTime ReadDate(string message)
        {
            while (true)
            {
                string input = ReadCancelableString(message);

                if (TryParseDate(input, out DateTime value))
                    return value;

                ShowValidationError(
                    "Please enter a valid date (dd.MM.yyyy).");
            }
        }

        // FUTURE DATE OR TODAY
        public static DateTime ReadFutureDate(string message)
        {
            while (true)
            {
                DateTime value = ReadDate(message);

                if (value.Date >= DateTime.Today)
                    return value;

                ShowValidationError(
                    "Date cannot be in the past.");
            }
        }

        // DATE FORMAT
        private static bool TryParseDate(
            string input,
            out DateTime value)
        {
            string[] formats =
            {
                "dd.MM.yyyy",
                "d.M.yyyy",
                "dd/MM/yyyy",
                "d/M/yyyy",
                "yyyy-MM-dd"
            };

            return DateTime.TryParseExact(
                input,
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out value);
        }

        // OPTIONAL INTEGER
        public static int? ReadOptionalInt(string message)
        {
            while (true)
            {
                string input = ReadCancelableString(message);

                if (string.IsNullOrWhiteSpace(input))
                    return null;

                if (int.TryParse(input, out int value))
                    return value;

                ShowValidationError(
                    "Please enter a valid integer.");
            }
        }

        // OPTIONAL DECIMAL
        public static decimal? ReadOptionalDecimal(
            string message)
        {
            while (true)
            {
                string input = ReadCancelableString(message);

                if (string.IsNullOrWhiteSpace(input))
                    return null;

                if (TryParseDecimal(input, out decimal value))
                    return value;

                ShowValidationError(
                    "Please enter a valid number.");
            }
        }

        // OPTIONAL NON-NEGATIVE DECIMAL
        public static decimal? ReadOptionalNonNegativeDecimal(
            string message)
        {
            while (true)
            {
                decimal? value = ReadOptionalDecimal(message);

                if (!value.HasValue || value.Value >= 0)
                    return value;

                ShowValidationError(
                    "Value cannot be negative.");
            }
        }

        // OPTIONAL DATE
        public static DateTime? ReadOptionalDate(
            string message)
        {
            while (true)
            {
                string input = ReadCancelableString(message);

                if (string.IsNullOrWhiteSpace(input))
                    return null;

                if (TryParseDate(input, out DateTime value))
                    return value;

                ShowValidationError(
                    "Please enter a valid date (dd.MM.yyyy).");
            }
        }

        // YES / NO CONFIRMATION
        public static bool ReadConfirmation(string message)
        {
            while (true)
            {
                string input = ReadCancelableString(message);

                if (input.Equals(
                    "y", StringComparison.OrdinalIgnoreCase))
                    return true;

                if (input.Equals(
                    "n", StringComparison.OrdinalIgnoreCase))
                    return false;

                ShowValidationError(
                    "Please enter y or n.");
            }
        }

        // SORT DIRECTION
        public static bool ReadSortDirection()
        {
            ConsoleHelper.ShowMenuOption(
                1, "Ascending (ASC)");

            ConsoleHelper.ShowMenuOption(
                2, "Descending (DESC)");

            Console.WriteLine();

            int choice = ReadIntInRange(
                "  » Select sort direction: ", 1, 2);

            return choice == 1;
        }
    }
}