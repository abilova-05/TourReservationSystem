using TourReservation.Business.Interfaces;
using TourReservation.DataAccess.Entities;
using TourReservationSystem.Helpers;

namespace TourReservationSystem.Menus
{
    public class AuthMenu
    {
        private readonly IAuthService _authService;

        public AuthMenu(IAuthService authService)
        {
            _authService = authService;
        }

        public User? Show()
        {
            while (true)
            {
                ConsoleHelper.ShowHeader("WELCOME");

                ConsoleHelper.ShowInfo(
                    "Your next adventure starts here!");

                Console.WriteLine();

                ConsoleHelper.ShowMenuOption(1, "Create an account");
                ConsoleHelper.ShowMenuOption(2, "Login to your account");
                ConsoleHelper.ShowMenuOption(0, "Exit application");

                Console.WriteLine();
                ConsoleHelper.ShowDivider();
                Console.WriteLine();

                try
                {
                    int choice = InputHelper.ReadIntInRange(
                        "  » Select an option: ", 0, 2);

                    switch (choice)
                    {
                        case 1:
                            Register();
                            break;

                        case 2:
                            return Login();

                        case 0:
                            return null;
                    }
                }
                catch (OperationCanceledException)
                {
                    continue;
                }
                catch (Exception ex)
                {
                    ConsoleHelper.ShowError(ex.Message);
                }

                ConsoleHelper.Pause();
            }
        }

        private void Register()
        {
            ConsoleHelper.ShowHeader("CREATE ACCOUNT");

            ConsoleHelper.ShowInfo(
                "Join us and discover new destinations.");

            Console.WriteLine();
            ConsoleHelper.ShowBackMessage();
            ConsoleHelper.ShowDivider();
            Console.WriteLine();

            string fullName = InputHelper.ReadValidatedString(
                "  » Full name: ",
                _authService.ValidateFullName);

            string email = InputHelper.ReadValidatedString(
                "  » Email: ",
                _authService.ValidateEmail);

            string password = InputHelper.ReadValidatedString(
                "  » Password: ",
                _authService.ValidatePassword,
                true);

            string confirmPassword = InputHelper.ReadValidatedString(
                "  » Confirm password: ",
                value => _authService.ValidateConfirmPassword(
                    password, value),
                true);

            _authService.Register(
                fullName,
                email,
                password,
                confirmPassword);

            Console.WriteLine();
            ConsoleHelper.ShowDivider();

            ConsoleHelper.ShowSuccess(
                "Registration successful!");

            ConsoleHelper.ShowInfo(
                "You can now login to your account.");
        }

        private User Login()
        {
            ConsoleHelper.ShowHeader("ACCOUNT LOGIN");

            ConsoleHelper.ShowInfo(
                "Welcome back, traveler!");

            Console.WriteLine();
            ConsoleHelper.ShowBackMessage();
            ConsoleHelper.ShowDivider();
            Console.WriteLine();

            string email = InputHelper.ReadValidatedString(
                "  » Email: ",
                _authService.ValidateLoginEmail);

            string password = InputHelper.ReadValidatedString(
                "  » Password: ",
                _authService.ValidateLoginPassword,
                true);

            var user = _authService.Login(email, password);

            Console.WriteLine();
            ConsoleHelper.ShowDivider();

            ConsoleHelper.ShowSuccess(
                $"Welcome, {user.FullName}!");

            ConsoleHelper.Pause();

            return user;
        }
    }
}