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

                Console.WriteLine("1. Create tour");
                Console.WriteLine("2. Show all tours");
                Console.WriteLine("3. Find tour by ID");
                Console.WriteLine("4. Update tour");
                Console.WriteLine("5. Delete tour");
                Console.WriteLine("6. Search tours");
                Console.WriteLine("7. Filter tours");
                Console.WriteLine("8. Show available seats");
                Console.WriteLine("9. Most booked tours");
                Console.WriteLine("0. Back to main menu");

                Console.WriteLine();

                int choice = InputHelper.ReadInt("Select an option: ");

                try
                {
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
                        default:
                            ConsoleHelper.ShowError("Invalid option.");
                            break;
                    }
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

            var tour = new Tour
            {
                Name = InputHelper.ReadString("Tour name: "),
                Destination = InputHelper.ReadString("Destination: "),
                StartDate = InputHelper.ReadDate("Start date: "),
                Price = InputHelper.ReadDecimal("Price: "),
                Capacity = InputHelper.ReadInt("Capacity: ")
            };

            _tourService.Create(tour);

            ConsoleHelper.ShowSuccess("Tour created successfully!");
        }

        private void ShowAllTours()
        {
            ConsoleHelper.ShowHeader("ALL TOURS");

            var tours = _tourService.GetAll();

            PrintTours(tours);
        }

        private void FindTour()
        {
            ConsoleHelper.ShowHeader("FIND TOUR");

            int id = InputHelper.ReadInt("Tour ID: ");

            var tour = _tourService.GetById(id);

            if (tour == null)
            {
                ConsoleHelper.ShowError("Tour not found.");
                return;
            }

            PrintTour(tour);
        }

        private void UpdateTour()
        {
            ConsoleHelper.ShowHeader("UPDATE TOUR");

            int id = InputHelper.ReadInt("Tour ID: ");

            var existingTour = _tourService.GetById(id);

            if (existingTour == null)
            {
                ConsoleHelper.ShowError("Tour not found.");
                return;
            }

            PrintTour(existingTour);

            var tour = new Tour
            {
                Id = id,
                Name = InputHelper.ReadString("New name: "),
                Destination = InputHelper.ReadString("New destination: "),
                StartDate = InputHelper.ReadDate("New start date: "),
                Price = InputHelper.ReadDecimal("New price: "),
                Capacity = InputHelper.ReadInt("New capacity: ")
            };

            _tourService.Update(tour);

            ConsoleHelper.ShowSuccess("Tour updated successfully!");
        }

        private void DeleteTour()
        {
            ConsoleHelper.ShowHeader("DELETE TOUR");

            int id = InputHelper.ReadInt("Tour ID: ");

            string confirmation = InputHelper.ReadString(
                "Are you sure? (y/n): ");

            if (!confirmation.Equals(
                "y", StringComparison.OrdinalIgnoreCase))
            {
                ConsoleHelper.ShowWarning("Operation cancelled.");
                return;
            }

            _tourService.Delete(id);

            ConsoleHelper.ShowSuccess("Tour deleted successfully!");
        }

        private void SearchTours()
        {
            ConsoleHelper.ShowHeader("SEARCH TOURS");

            string keyword = InputHelper.ReadString("Keyword: ");

            var tours = _tourService.SearchTours(keyword);

            PrintTours(tours);
        }

        private void FilterTours()
        {
            ConsoleHelper.ShowHeader("FILTER TOURS");

            Console.WriteLine(
                "Leave a field empty to skip that filter.");

            string destination = InputHelper.ReadString(
                "Destination: ");

            decimal? minPrice = InputHelper.ReadOptionalDecimal(
                "Minimum price: ");

            decimal? maxPrice = InputHelper.ReadOptionalDecimal(
                "Maximum price: ");

            DateTime? startDate = InputHelper.ReadOptionalDate(
                "From date: ");

            DateTime? endDate = InputHelper.ReadOptionalDate(
                "To date: ");

            bool ascending = InputHelper.ReadSortDirection();

            var tours = _tourService.FilterTours(
                string.IsNullOrWhiteSpace(destination)
                    ? null
                    : destination,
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

            int id = InputHelper.ReadInt("Tour ID: ");

            int availableSeats = _tourService.GetAvailableSeats(id);

            ConsoleHelper.ShowSuccess(
                $"Available seats: {availableSeats}");
        }

        private void ShowMostBookedTours()
        {
            ConsoleHelper.ShowHeader("MOST BOOKED TOURS");

            int topCount = InputHelper.ReadInt(
                "Number of tours: ");

            var tours = _tourService.GetMostBookedTours(topCount);

            if (tours.Count == 0)
            {
                ConsoleHelper.ShowWarning("No tours found.");
                return;
            }

            int rank = 1;

            foreach (var tour in tours)
            {
                Console.WriteLine(
                    $"{rank}. {tour.TourName} | " +
                    $"Booked seats: {tour.BookedSeats}");

                rank++;
            }
        }

        private void PrintTours(List<Tour> tours)
        {
            if (tours.Count == 0)
            {
                ConsoleHelper.ShowWarning("No tours found.");
                return;
            }

            foreach (var tour in tours)
            {
                PrintTour(tour);
            }
        }

        private void PrintTour(Tour tour)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine($"Tour #{tour.Id} - {tour.Name}");

            Console.ResetColor();

            Console.WriteLine($"Destination: {tour.Destination}");
            Console.WriteLine($"Start date: {tour.StartDate:dd.MM.yyyy}");
            Console.WriteLine($"Price: {tour.Price:F2} AZN");
            Console.WriteLine($"Capacity: {tour.Capacity}");
            Console.WriteLine("----------------------------------------");
        }
    }
}