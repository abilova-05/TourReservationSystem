namespace TourReservationSystem.Helpers
{
    public static class ConsoleHelper
    {
        private const int Width = 58;

        public static void ShowHeader(string title)
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine();
            Console.WriteLine("╔" + new string('═', Width) + "╗");

            WriteCentered("TOUR RESERVATION SYSTEM");

            Console.ForegroundColor = ConsoleColor.DarkGray;

            WriteCentered("Explore • Book • Travel");

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("╠" + new string('═', Width) + "╣");

            WriteCentered(title.ToUpper());

            Console.WriteLine("╚" + new string('═', Width) + "╝");

            Console.ResetColor();
            Console.WriteLine();
        }

        private static void WriteCentered(string text)
        {
            int left = Math.Max(0, (Width - text.Length) / 2);
            int right = Math.Max(0, Width - text.Length - left);

            Console.WriteLine(
                "║" + new string(' ', left) +
                text + new string(' ', right) + "║");
        }

        public static void ShowMenuOption(int number, string text)
        {
            Console.ForegroundColor = number == 0
                ? ConsoleColor.Red
                : ConsoleColor.Cyan;

            Console.Write($"  [ {number} ]  ");

            Console.ResetColor();
            Console.WriteLine(text);
        }

        public static void ShowDivider()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(new string('─', Width + 2));
            Console.ResetColor();
        }

        public static void ShowSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"  [✓] {message}");
            Console.ResetColor();
        }

        public static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"  [✗] {message}");
            Console.ResetColor();
        }

        public static void ShowWarning(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"  [!] {message}");
            Console.ResetColor();
        }

        public static void ShowInfo(string message)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  {message}");
            Console.ResetColor();
        }

        public static void ShowBackMessage()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("  [ESC] Return to main menu");
            Console.ResetColor();
            Console.WriteLine();
        }

        public static void Pause()
        {
            Console.WriteLine();
            ShowDivider();

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("  Press any key to continue...");
            Console.ResetColor();

            Console.ReadKey(true);
        }
    }
}