using System.Text;
using TourReservation.DataAccess.Context;
using TourReservation.DataAccess.Repositories;
using TourReservation.Business.Services;
using TourReservationSystem.Menus;
using TourReservationSystem.Helpers;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

using var context = new AppDbContext();

// Repository Layer
var tourRepository = new TourRepository(context);
var bookingRepository = new BookingRepository(context);
var userRepository = new UserRepository(context);

// Business Layer
var tourService = new TourService(
    tourRepository,
    bookingRepository);

var bookingService = new BookingService(
    bookingRepository,
    tourRepository);

var authService = new AuthService(userRepository);

// Presentation Layer
var tourMenu = new TourMenu(tourService);

var bookingMenu = new BookingMenu(
    bookingService,
    tourService);

var authMenu = new AuthMenu(authService);

var mainMenu = new MainMenu(
    tourMenu,
    bookingMenu);

// Start application
while (true)
{
    var user = authMenu.Show();

    if (user == null)
        break;

    bool logout = mainMenu.Show(user);

    if (!logout)
        break;
}

// Exit application
ConsoleHelper.ShowHeader("GOODBYE");

ConsoleHelper.ShowSuccess(
    "Thank you for using Tour Reservation System!");