using TourReservation.DataAccess.Entities;
using TourReservationSystem.Helpers;

namespace TourReservationSystem.Menus
{
    public class MainMenu
    {
        private readonly TourMenu _tourMenu;
        private readonly BookingMenu _bookingMenu;

        public MainMenu(
            TourMenu tourMenu,
            BookingMenu bookingMenu)
        {
            _tourMenu = tourMenu;
            _bookingMenu = bookingMenu;
        }

        public bool Show(User user)
        {
            while (true)
            {
                ConsoleHelper.ShowHeader("DASHBOARD");

                ConsoleHelper.ShowSuccess(
                    $"Welcome, {user.FullName}!");

                ConsoleHelper.ShowInfo(
                    $"Signed in as: {user.Email}");

                Console.WriteLine();
                ConsoleHelper.ShowDivider();
                Console.WriteLine();

                ConsoleHelper.ShowInfo("MANAGEMENT");

                Console.WriteLine();

                ConsoleHelper.ShowMenuOption(
                    1, "Tour Management");

                ConsoleHelper.ShowMenuOption(
                    2, "Booking Management");

                Console.WriteLine();
                ConsoleHelper.ShowDivider();
                Console.WriteLine();

                ConsoleHelper.ShowInfo("ACCOUNT");

                Console.WriteLine();

                ConsoleHelper.ShowMenuOption(
                    3, "Logout");

                ConsoleHelper.ShowMenuOption(
                    0, "Exit application");

                Console.WriteLine();
                ConsoleHelper.ShowDivider();
                Console.WriteLine();

                try
                {
                    int choice = InputHelper.ReadIntInRange(
                        "  » Select an option: ", 0, 3);

                    switch (choice)
                    {
                        case 1:
                            _tourMenu.Show();
                            break;

                        case 2:
                            _bookingMenu.Show();
                            break;

                        case 3:
                            return true;

                        case 0:
                            return false;
                    }
                }
                catch (OperationCanceledException)
                {
                    continue;
                }
                catch (Exception ex)
                {
                    ConsoleHelper.ShowError(ex.Message);
                    ConsoleHelper.Pause();
                }
            }
        }
    }
}
