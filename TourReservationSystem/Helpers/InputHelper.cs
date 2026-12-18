namespace TourReservationSystem.Helpers
{
    public static class InputHelper
    {
        public static string ReadString(string message)
        {
            Console.Write(message);
            return Console.ReadLine()?.Trim() ?? string.Empty;
        }

        public static int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;

                ConsoleHelper.ShowError("Enter a valid integer.");
            }
        }

        public static decimal ReadDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out decimal value))
                    return value;

                ConsoleHelper.ShowError("Enter a valid number.");
            }
        }

        public static DateTime ReadDate(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (DateTime.TryParse(Console.ReadLine(), out DateTime value))
                    return value;

                ConsoleHelper.ShowError("Enter a valid date.");
            }
        }

        public static int? ReadOptionalInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                var input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    return null;

                if (int.TryParse(input, out int value))
                    return value;

                ConsoleHelper.ShowError("Enter a valid integer.");
            }
        }

        public static decimal? ReadOptionalDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);
                var input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    return null;

                if (decimal.TryParse(input, out decimal value))
                    return value;

                ConsoleHelper.ShowError("Enter a valid number.");
            }
        }

        public static DateTime? ReadOptionalDate(string message)
        {
            while (true)
            {
                Console.Write(message);
                var input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    return null;

                if (DateTime.TryParse(input, out DateTime value))
                    return value;

                ConsoleHelper.ShowError("Enter a valid date.");
            }
        }

        public static bool ReadSortDirection()
        {
            while (true)
            {
                Console.WriteLine("1. ASC");
                Console.WriteLine("2. DESC");

                int choice = ReadInt("Select sort direction: ");

                if (choice == 1)
                    return true;

                if (choice == 2)
                    return false;

                ConsoleHelper.ShowError("Invalid option.");
            }
        }
    }
}