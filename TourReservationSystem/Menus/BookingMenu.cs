using TourReservation.Business.Interfaces;
using TourReservation.DataAccess.Entities;
using TourReservation.DataAccess.Enums;
using TourReservationSystem.Helpers;

namespace TourReservationSystem.Menus
{
    public class BookingMenu
    {
        private readonly IBookingService _bookingService;
        private readonly ITourService _tourService;

        public BookingMenu(
            IBookingService bookingService,
            ITourService tourService)
        {
            _bookingService = bookingService;
            _tourService = tourService;
        }

        public void Show()
        {
            while (true)
            {
                ConsoleHelper.ShowHeader("BOOKING MANAGEMENT");

                ConsoleHelper.ShowInfo("BOOKING OPERATIONS");
                Console.WriteLine();

                ConsoleHelper.ShowMenuOption(1, "Create booking");
                ConsoleHelper.ShowMenuOption(2, "Show all bookings");
                ConsoleHelper.ShowMenuOption(3, "Find booking by ID");
                ConsoleHelper.ShowMenuOption(4, "Update booking");
                ConsoleHelper.ShowMenuOption(5, "Delete booking");

                Console.WriteLine();
                ConsoleHelper.ShowDivider();

                ConsoleHelper.ShowInfo("SEARCH & FILTER");
                Console.WriteLine();

                ConsoleHelper.ShowMenuOption(6, "Show bookings by tour");
                ConsoleHelper.ShowMenuOption(7, "Search bookings");
                ConsoleHelper.ShowMenuOption(8, "Filter bookings");

                Console.WriteLine();
                ConsoleHelper.ShowDivider();

                ConsoleHelper.ShowInfo("BOOKING STATUS");

                ConsoleHelper.ShowMenuOption(9, "Cancel booking");

                Console.WriteLine();
                ConsoleHelper.ShowDivider();

                ConsoleHelper.ShowMenuOption(0, "Back to dashboard");

                ConsoleHelper.ShowDivider();
                ConsoleHelper.ShowInfo("[ESC] Cancel operation");

                try
                {
                    int choice = InputHelper.ReadIntInRange(
                        "  » Select an option: ", 0, 9);

                    switch (choice)
                    {
                        case 1:
                            CreateBooking();
                            break;

                        case 2:
                            ShowAllBookings();
                            break;

                        case 3:
                            FindBooking();
                            break;

                        case 4:
                            UpdateBooking();
                            break;

                        case 5:
                            DeleteBooking();
                            break;

                        case 6:
                            ShowBookingsByTour();
                            break;

                        case 7:
                            SearchBookings();
                            break;

                        case 8:
                            FilterBookings();
                            break;

                        case 9:
                            CancelBooking();
                            break;

                        case 0:
                            return;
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

        private void CreateBooking()
        {
            ConsoleHelper.ShowHeader("CREATE BOOKING");

            ConsoleHelper.ShowInfo(
                "Choose a tour and reserve your seats.");

            Console.WriteLine();

            if (!ShowAvailableTours())
                return;

            if (!_tourService.GetAll().Any(
                t => _tourService.GetAvailableSeats(t.Id) > 0))
            {
                ConsoleHelper.ShowWarning(
                    "All tours are sold out.");
                return;
            }

            Tour tour;
            int availableSeats;

            while (true)
            {
                tour = ReadExistingTour();

                availableSeats =
                    _tourService.GetAvailableSeats(tour.Id);

                if (availableSeats > 0)
                    break;

                ConsoleHelper.ShowWarning(
                    "This tour is sold out. Choose another tour.");
            }

            ConsoleHelper.ShowSuccess(
                $"Available seats: {availableSeats}");

            Console.WriteLine();

            var booking = new Booking
            {
                TourId = tour.Id,

                CustomerName = ReadCustomerName(
                    "  » Customer name: "),

                SeatCount = InputHelper.ReadIntInRange(
                    "  » Seat count: ", 1, availableSeats)
            };

            _bookingService.Create(booking);

            ConsoleHelper.ShowDivider();

            ConsoleHelper.ShowSuccess(
                "Booking created successfully!");

            PrintBooking(booking);
        }

        private void ShowAllBookings()
        {
            ConsoleHelper.ShowHeader("ALL BOOKINGS");

            PrintBookings(_bookingService.GetAll());
        }

        private void FindBooking()
        {
            ConsoleHelper.ShowHeader("FIND BOOKING");

            var booking = ReadExistingBooking();

            PrintBooking(booking);
        }

        private void UpdateBooking()
        {
            ConsoleHelper.ShowHeader("UPDATE BOOKING");

            var existingBooking = ReadExistingBooking();

            ConsoleHelper.ShowInfo("CURRENT BOOKING DETAILS");

            PrintBooking(existingBooking);

            if (existingBooking.Status == BookingStatus.Cancelled)
            {
                ConsoleHelper.ShowWarning(
                    "Cancelled bookings cannot be updated.");
                return;
            }

            int availableSeats = _tourService.GetAvailableSeats(
                existingBooking.TourId);

            int maxSeats = availableSeats
                + existingBooking.SeatCount;

            var tour = _tourService.GetById(
                existingBooking.TourId);

            if (tour == null)
                throw new Exception("Tour not found.");

            Console.WriteLine();

            ConsoleHelper.ShowInfo("ENTER NEW DETAILS");

            Console.WriteLine($"  Tour: {tour.Name}");

            Console.WriteLine(
                $"  Current tour price: {tour.Price:F2} AZN");

            Console.WriteLine(
                $"  Maximum allowed seats: {maxSeats}");

            Console.WriteLine();

            var booking = new Booking
            {
                Id = existingBooking.Id,

                TourId = existingBooking.TourId,

                CustomerName = ReadCustomerName(
                    "  » New customer name: "),

                SeatCount = InputHelper.ReadIntInRange(
                    "  » New seat count: ", 1, maxSeats)
            };

            _bookingService.Update(booking);

            ConsoleHelper.ShowDivider();

            ConsoleHelper.ShowSuccess(
                "Booking updated successfully!");

            var updatedBooking =
                _bookingService.GetById(booking.Id);

            if (updatedBooking != null)
                PrintBooking(updatedBooking);
        }

        private void DeleteBooking()
        {
            ConsoleHelper.ShowHeader("DELETE BOOKING");

            var booking = ReadExistingBooking();

            PrintBooking(booking);

            ConsoleHelper.ShowWarning(
                "This action permanently deletes the booking.");

            bool confirmed = InputHelper.ReadConfirmation(
                "  » Are you sure? (y/n): ");

            if (!confirmed)
            {
                ConsoleHelper.ShowWarning(
                    "Operation cancelled.");
                return;
            }

            _bookingService.Delete(booking.Id);

            ConsoleHelper.ShowSuccess(
                "Booking deleted successfully!");
        }

        private void ShowBookingsByTour()
        {
            ConsoleHelper.ShowHeader("BOOKINGS BY TOUR");

            if (!ShowAvailableTours())
                return;

            var tour = ReadExistingTour();

            ConsoleHelper.ShowInfo($"Tour: {tour.Name}");

            var bookings =
                _bookingService.GetBookingsByTour(tour.Id);

            PrintBookings(bookings);
        }

        private void SearchBookings()
        {
            ConsoleHelper.ShowHeader("SEARCH BOOKINGS");

            ConsoleHelper.ShowInfo(
                "Search reservations by customer name.");

            string customerName = InputHelper.ReadString(
                "  » Customer name: ");

            var bookings =
                _bookingService.SearchBookings(customerName);

            PrintBookings(bookings);
        }

        private void FilterBookings()
        {
            ConsoleHelper.ShowHeader("FILTER BOOKINGS");

            ConsoleHelper.ShowInfo(
                "Leave a field empty to skip that filter.");

            ConsoleHelper.ShowDivider();

            BookingStatus? status = ReadOptionalStatus();

            DateTime? startDate = InputHelper.ReadOptionalDate(
                "  » From date (dd.MM.yyyy): ");

            DateTime? endDate;

            while (true)
            {
                endDate = InputHelper.ReadOptionalDate(
                    "  » To date (dd.MM.yyyy): ");

                if (startDate.HasValue &&
                    endDate.HasValue &&
                    endDate.Value < startDate.Value)
                {
                    ConsoleHelper.ShowError(
                        "End date cannot be earlier than start date.");
                    continue;
                }

                break;
            }

            ConsoleHelper.ShowDivider();

            ConsoleHelper.ShowInfo("SORT BY SEAT COUNT");

            bool ascending = InputHelper.ReadSortDirection();

            var bookings = _bookingService.FilterBookings(
                status,
                startDate,
                endDate,
                ascending);

            PrintBookings(bookings);
        }

        private void CancelBooking()
        {
            ConsoleHelper.ShowHeader("CANCEL BOOKING");

            var booking = ReadExistingBooking();

            PrintBooking(booking);

            if (booking.Status == BookingStatus.Cancelled)
            {
                ConsoleHelper.ShowWarning(
                    "This booking is already cancelled.");
                return;
            }

            ConsoleHelper.ShowWarning(
                "Reserved seats will become available again.");

            ConsoleHelper.ShowInfo(
                "The booking record will remain in the system.");

            bool confirmed = InputHelper.ReadConfirmation(
                "  » Cancel this booking? (y/n): ");

            if (!confirmed)
            {
                ConsoleHelper.ShowWarning(
                    "Operation cancelled.");
                return;
            }

            _bookingService.CancelBooking(booking.Id);

            ConsoleHelper.ShowDivider();

            ConsoleHelper.ShowSuccess(
                "Booking cancelled successfully!");

            Console.WriteLine(
                $"  Available seats: " +
                $"{_tourService.GetAvailableSeats(booking.TourId)}");
        }

        private BookingStatus? ReadOptionalStatus()
        {
            while (true)
            {
                ConsoleHelper.ShowInfo("BOOKING STATUS");

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("  [ 1 ] Active");

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  [ 2 ] Cancelled");

                Console.ResetColor();

                ConsoleHelper.ShowInfo("[Enter] All statuses");

                int? choice = InputHelper.ReadOptionalInt(
                    "  » Select status: ");

                if (choice == null)
                    return null;

                if (choice == 1)
                    return BookingStatus.Active;

                if (choice == 2)
                    return BookingStatus.Cancelled;

                ConsoleHelper.ShowError("Invalid status.");
            }
        }

        private Tour ReadExistingTour()
        {
            if (_tourService.GetAll().Count == 0)
                throw new Exception("No tours found.");

            while (true)
            {
                int id = InputHelper.ReadPositiveInt(
                    "  » Tour ID: ");

                var tour = _tourService.GetById(id);

                if (tour != null)
                    return tour;

                ConsoleHelper.ShowError("Tour not found.");
            }
        }

        private Booking ReadExistingBooking()
        {
            if (_bookingService.GetAll().Count == 0)
                throw new Exception("No bookings found.");

            while (true)
            {
                int id = InputHelper.ReadPositiveInt(
                    "  » Booking ID: ");

                var booking = _bookingService.GetById(id);

                if (booking != null)
                    return booking;

                ConsoleHelper.ShowError("Booking not found.");
            }
        }

        private string ReadCustomerName(string message)
        {
            while (true)
            {
                string name = InputHelper.ReadRequiredString(
                    message, "Customer name");

                if (name.Any(char.IsDigit))
                {
                    ConsoleHelper.ShowError(
                        "Customer name cannot contain numbers.");
                    continue;
                }

                return name;
            }
        }

        private bool ShowAvailableTours()
        {
            var tours = _tourService.GetAll();

            if (tours.Count == 0)
            {
                ConsoleHelper.ShowWarning("No tours found.");
                return false;
            }

            ConsoleHelper.ShowInfo("TOUR LIST");

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(
                $"  {"ID",-5} " +
                $"{"TOUR NAME",-25} " +
                $"{"PRICE (AZN)",14} " +
                $"{"AVAILABLE",12}");

            Console.ResetColor();

            Console.WriteLine(new string('─', 61));

            foreach (var tour in tours)
            {
                int availableSeats =
                    _tourService.GetAvailableSeats(tour.Id);

                Console.ForegroundColor = ConsoleColor.Cyan;

                Console.Write($"  {tour.Id,-5} ");

                Console.ResetColor();

                Console.Write(
                    $"{FitText(tour.Name, 25),-25} ");

                Console.ForegroundColor = ConsoleColor.Green;

                Console.Write($"{tour.Price,14:F2} ");

                Console.ForegroundColor = availableSeats > 0
                    ? ConsoleColor.Green
                    : ConsoleColor.Red;

                string availability = availableSeats > 0
                    ? availableSeats.ToString()
                    : "SOLD OUT";

                Console.WriteLine($"{availability,12}");

                Console.ResetColor();
            }

            Console.WriteLine(new string('─', 61));

            return true;
        }

        private void PrintBookings(List<Booking> bookings)
        {
            if (bookings.Count == 0)
            {
                ConsoleHelper.ShowWarning("No bookings found.");
                return;
            }

            int activeCount = bookings.Count(
                b => b.Status == BookingStatus.Active);

            int cancelledCount = bookings.Count(
                b => b.Status == BookingStatus.Cancelled);

            ConsoleHelper.ShowInfo(
                $"Total bookings: {bookings.Count}");

            Console.ForegroundColor = ConsoleColor.Green;

            Console.Write($"  Active: {activeCount}");

            Console.ResetColor();
            Console.Write("  |  ");

            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine($"Cancelled: {cancelledCount}");

            Console.ResetColor();

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(
                $"  {"ID",-5} " +
                $"{"TOUR ID",-8} " +
                $"{"CUSTOMER",-22} " +
                $"{"SEATS",6} " +
                $"{"TOTAL (AZN)",14} " +
                $"{"STATUS",-12} " +
                $"{"CREATED AT",-16}");

            Console.ResetColor();

            Console.WriteLine(new string('─', 91));

            foreach (var booking in bookings)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;

                Console.Write($"  {booking.Id,-5} ");

                Console.ResetColor();

                Console.Write(
                    $"{booking.TourId,-8} " +
                    $"{FitText(booking.CustomerName, 22),-22} " +
                    $"{booking.SeatCount,6} ");

                Console.ForegroundColor = ConsoleColor.Green;

                Console.Write($"{booking.TotalPrice,14:F2} ");

                Console.ForegroundColor =
                    booking.Status == BookingStatus.Active
                        ? ConsoleColor.Green
                        : ConsoleColor.Red;

                Console.Write($"{booking.Status,-12} ");

                Console.ResetColor();

                Console.WriteLine(
                    $"{booking.CreatedAt:dd.MM.yyyy HH:mm}");
            }

            Console.WriteLine(new string('─', 91));
        }

        private void PrintBooking(Booking booking)
        {
            ConsoleHelper.ShowDivider();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine($"  BOOKING #{booking.Id}");

            Console.ResetColor();

            ConsoleHelper.ShowDivider();

            var tour = _tourService.GetById(booking.TourId);

            Console.WriteLine(
                $"  {"Tour ID:",-18} {booking.TourId}");

            Console.WriteLine(
                $"  {"Tour:",-18} {tour?.Name ?? "Unknown"}");

            Console.WriteLine(
                $"  {"Customer:",-18} {booking.CustomerName}");

            Console.WriteLine(
                $"  {"Seat count:",-18} {booking.SeatCount}");

            Console.Write($"  {"Total price:",-18} ");

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine($"{booking.TotalPrice:F2} AZN");

            Console.ResetColor();

            Console.Write($"  {"Status:",-18} ");

            Console.ForegroundColor =
                booking.Status == BookingStatus.Active
                    ? ConsoleColor.Green
                    : ConsoleColor.Red;

            Console.WriteLine(booking.Status);

            Console.ResetColor();

            Console.WriteLine(
                $"  {"Created at:",-18} " +
                $"{booking.CreatedAt:dd.MM.yyyy HH:mm:ss}");

            string updatedDate = booking.UpdatedDate.HasValue
                ? booking.UpdatedDate.Value.ToString(
                    "dd.MM.yyyy HH:mm:ss")
                : "Not updated";

            Console.WriteLine(
                $"  {"Updated at:",-18} {updatedDate}");

            ConsoleHelper.ShowDivider();
        }

        private static string FitText(string text, int maxLength)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            if (text.Length <= maxLength)
                return text;

            return text.Substring(0, maxLength - 3) + "...";
        }
    }
}