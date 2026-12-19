using TourReservation.Business.Interfaces;
using TourReservation.DataAccess.Entities;
using TourReservationSystem.Helpers;

namespace TourReservationSystem.Menus
{
    public class TourMenu
    {
        private readonly ITourService _tourService;

        public TourMenu(ITourService tourService)
        {
            _tourService = tourService;
        }

        public void Show()
        {
            while (true)
            {
                ConsoleHelper.ShowHeader("TOUR MANAGEMENT");

                ConsoleHelper.ShowInfo("BOOKING & TOUR OPERATIONS");
                Console.WriteLine();

                ConsoleHelper.ShowMenuOption(1, "Create tour");
                ConsoleHelper.ShowMenuOption(2, "Show all tours");
                ConsoleHelper.ShowMenuOption(3, "Find tour by ID");
                ConsoleHelper.ShowMenuOption(4, "Update tour");
                ConsoleHelper.ShowMenuOption(5, "Delete tour");

                Console.WriteLine();
                ConsoleHelper.ShowDivider();
                Console.WriteLine();

                ConsoleHelper.ShowInfo("SEARCH & FILTER");

                ConsoleHelper.ShowMenuOption(6, "Search tours");
                ConsoleHelper.ShowMenuOption(7, "Filter tours");

                Console.WriteLine();
                ConsoleHelper.ShowDivider();
                Console.WriteLine();

                ConsoleHelper.ShowInfo("STATISTICS");

                ConsoleHelper.ShowMenuOption(8, "Show available seats");
                ConsoleHelper.ShowMenuOption(9, "Most booked tours");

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
                            CreateTour();
                            break;

                        case 2:
                            ShowAllTours();
                            break;

                        case 3:
                            FindTour();
                            break;

                        case 4:
                            UpdateTour();
                            break;

                        case 5:
                            DeleteTour();
                            break;

                        case 6:
                            SearchTours();
                            break;

                        case 7:
                            FilterTours();
                            break;

                        case 8:
                            ShowAvailableSeats();
                            break;

                        case 9:
                            ShowMostBookedTours();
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

        private void CreateTour()
        {
            ConsoleHelper.ShowHeader("CREATE TOUR");

            ConsoleHelper.ShowInfo(
                "Enter the details of your new tour.");

            ConsoleHelper.ShowDivider();

            var tour = new Tour
            {
                Name = ReadTourText(
                    "  » Tour name: ", "Tour name"),

                Destination = ReadTourText(
                    "  » Destination: ", "Destination"),

                StartDate = InputHelper.ReadFutureDate(
                    "  » Start date (dd.MM.yyyy): "),

                Price = ReadPrice(
                    "  » Price (AZN): "),

                Capacity = InputHelper.ReadPositiveInt(
                    "  » Capacity: ")
            };

            _tourService.Create(tour);

            ConsoleHelper.ShowDivider();
            ConsoleHelper.ShowSuccess(
                "Tour created successfully!");
        }

        private void ShowAllTours()
        {
            ConsoleHelper.ShowHeader("ALL TOURS");

            PrintTours(_tourService.GetAll());
        }

        private void FindTour()
        {
            ConsoleHelper.ShowHeader("FIND TOUR");

            var tour = ReadExistingTour();

            PrintTour(tour);
        }

        private void UpdateTour()
        {
            ConsoleHelper.ShowHeader("UPDATE TOUR");

            var existingTour = ReadExistingTour();

            ConsoleHelper.ShowInfo("CURRENT TOUR DETAILS");

            PrintTour(existingTour);

            int bookedSeats = existingTour.Capacity
                - _tourService.GetAvailableSeats(existingTour.Id);

            ConsoleHelper.ShowInfo("ENTER NEW DETAILS");

            var tour = new Tour
            {
                Id = existingTour.Id,

                Name = ReadTourText(
                    "  » New name: ", "Tour name"),

                Destination = ReadTourText(
                    "  » New destination: ", "Destination"),

                StartDate = InputHelper.ReadFutureDate(
                    "  » New start date (dd.MM.yyyy): "),

                Price = ReadPrice(
                    "  » New price (AZN): "),

                Capacity = ReadCapacity(bookedSeats)
            };

            _tourService.Update(tour);

            ConsoleHelper.ShowDivider();

            ConsoleHelper.ShowSuccess(
                "Tour updated successfully!");
        }

        private void DeleteTour()
        {
            ConsoleHelper.ShowHeader("DELETE TOUR");

            var tour = ReadExistingTour();

            PrintTour(tour);

            ConsoleHelper.ShowWarning(
                "This action cannot be undone.");

            bool confirmed = InputHelper.ReadConfirmation(
                "  » Are you sure? (y/n): ");

            if (!confirmed)
            {
                ConsoleHelper.ShowWarning(
                    "Operation cancelled.");
                return;
            }

            _tourService.Delete(tour.Id);

            ConsoleHelper.ShowSuccess(
                "Tour deleted successfully!");
        }

        private void SearchTours()
        {
            ConsoleHelper.ShowHeader("SEARCH TOURS");

            ConsoleHelper.ShowInfo(
                "Search by tour name or destination.");

            string keyword = InputHelper.ReadString(
                "  » Keyword: ");

            var tours = _tourService.SearchTours(keyword);

            PrintTours(tours);
        }

        private void FilterTours()
        {
            ConsoleHelper.ShowHeader("FILTER TOURS");

            ConsoleHelper.ShowInfo(
                "Leave a field empty to skip that filter.");

            ConsoleHelper.ShowDivider();

            string? destination = InputHelper.ReadOptionalString(
                "  » Destination: ");

            decimal? minPrice =
                InputHelper.ReadOptionalNonNegativeDecimal(
                    "  » Minimum price: ");

            decimal? maxPrice;

            while (true)
            {
                maxPrice =
                    InputHelper.ReadOptionalNonNegativeDecimal(
                        "  » Maximum price: ");

                if (minPrice.HasValue &&
                    maxPrice.HasValue &&
                    maxPrice.Value < minPrice.Value)
                {
                    ConsoleHelper.ShowError(
                        "Maximum price cannot be less than minimum price.");
                    continue;
                }

                break;
            }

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
            ConsoleHelper.ShowInfo("SORT BY PRICE");

            bool ascending = InputHelper.ReadSortDirection();

            var tours = _tourService.FilterTours(
                destination,
                minPrice,
                maxPrice,
                startDate,
                endDate,
                ascending);

            PrintTours(tours);
        }

        private void ShowAvailableSeats()
        {
            ConsoleHelper.ShowHeader("AVAILABLE SEATS");

            var tour = ReadExistingTour();

            int availableSeats =
                _tourService.GetAvailableSeats(tour.Id);

            ConsoleHelper.ShowDivider();

            Console.WriteLine($"  Tour: {tour.Name}");

            if (availableSeats == 0)
            {
                ConsoleHelper.ShowWarning(
                    "SOLD OUT — No available seats.");
            }
            else
            {
                ConsoleHelper.ShowSuccess(
                    $"Available seats: {availableSeats}");
            }
        }

        private void ShowMostBookedTours()
        {
            ConsoleHelper.ShowHeader("MOST BOOKED TOURS");

            int topCount = InputHelper.ReadPositiveInt(
                "  » Number of tours: ");

            var tours =
                _tourService.GetMostBookedTours(topCount);

            if (tours.Count == 0)
            {
                ConsoleHelper.ShowWarning("No tours found.");
                return;
            }

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(
                $"  {"RANK",-8} {"TOUR NAME",-30} {"BOOKED SEATS",12}");

            Console.ResetColor();

            Console.WriteLine(new string('─', 54));

            int rank = 1;

            foreach (var tour in tours)
            {
                Console.ForegroundColor = rank == 1
                    ? ConsoleColor.Yellow
                    : ConsoleColor.Cyan;

                Console.Write($"  #{rank,-7} ");

                Console.ResetColor();

                Console.Write(
                    $"{FitText(tour.TourName, 30),-30} ");

                Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine(
                    $"{tour.BookedSeats,12}");

                Console.ResetColor();

                rank++;
            }

            Console.WriteLine(new string('─', 54));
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

        private decimal ReadPrice(string message)
        {
            while (true)
            {
                decimal price =
                    InputHelper.ReadPositiveDecimal(message);

                if (price > 9999999999999999.99m)
                {
                    ConsoleHelper.ShowError("Price is too large.");
                    continue;
                }

                if (decimal.Round(price, 2) != price)
                {
                    ConsoleHelper.ShowError(
                        "Price cannot have more than two decimal places.");
                    continue;
                }

                return price;
            }
        }

        private int ReadCapacity(int bookedSeats)
        {
            while (true)
            {
                int capacity = InputHelper.ReadPositiveInt(
                    "  » New capacity: ");

                if (capacity >= bookedSeats)
                    return capacity;

                ConsoleHelper.ShowError(
                    $"Capacity cannot be less than {bookedSeats} booked seats.");
            }
        }

        private void PrintTours(List<Tour> tours)
        {
            if (tours.Count == 0)
            {
                ConsoleHelper.ShowWarning("No tours found.");
                return;
            }

            ConsoleHelper.ShowInfo(
                $"Total tours: {tours.Count}");

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(
                $"  {"ID",-5} " +
                $"{"TOUR NAME",-22} " +
                $"{"DESTINATION",-18} " +
                $"{"START DATE",-12} " +
                $"{"PRICE (AZN)",14} " +
                $"{"CAPACITY",8}");

            Console.ResetColor();

            Console.WriteLine(new string('─', 86));

            foreach (var tour in tours)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;

                Console.Write($"  {tour.Id,-5} ");

                Console.ResetColor();

                Console.Write(
                    $"{FitText(tour.Name, 22),-22} " +
                    $"{FitText(tour.Destination, 18),-18} " +
                    $"{tour.StartDate:dd.MM.yyyy}   ");

                Console.ForegroundColor = ConsoleColor.Green;

                Console.Write($"{tour.Price,14:F2} ");

                Console.ResetColor();

                Console.WriteLine($"{tour.Capacity,8}");
            }

            Console.WriteLine(new string('─', 86));
        }

        private void PrintTour(Tour tour)
        {
            ConsoleHelper.ShowDivider();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(
                $"  TOUR #{tour.Id} — {tour.Name}");

            Console.ResetColor();

            ConsoleHelper.ShowDivider();

            Console.WriteLine(
                $"  {"Destination:",-16} {tour.Destination}");

            Console.WriteLine(
                $"  {"Start date:",-16} {tour.StartDate:dd.MM.yyyy}");

            Console.Write(
                $"  {"Price:",-16} ");

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine($"{tour.Price:F2} AZN");

            Console.ResetColor();

            Console.WriteLine(
                $"  {"Capacity:",-16} {tour.Capacity} seats");

            Console.WriteLine(
                $"  {"Available:",-16} " +
                $"{_tourService.GetAvailableSeats(tour.Id)} seats");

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
        private string ReadTourText(string message, string fieldName)
        {
            return InputHelper.ReadValidatedString(message, value =>
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception($"{fieldName} is required.");

                if (value.Trim().Length > 100)
                    throw new Exception(
                        $"{fieldName} cannot exceed 100 characters.");

                if (!value.Any(char.IsLetter))
                    throw new Exception(
                        $"{fieldName} must contain letters.");
            });
        }
    }
}