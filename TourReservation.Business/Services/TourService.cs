using TourReservation.Business.Interfaces;
using TourReservation.DataAccess.Entities;
using TourReservation.DataAccess.Interfaces;
using TourReservation.DataAccess.Enums;

namespace TourReservation.Business.Services
{
    public class TourService : ITourService
    {
        private readonly ITourRepository _tourRepository;
        private readonly IBookingRepository _bookingRepository;

        public TourService(
            ITourRepository tourRepository,
            IBookingRepository bookingRepository)
        {
            _tourRepository = tourRepository;
            _bookingRepository = bookingRepository;
        }

        // CREATE
        public void Create(Tour tour)
        {
            ValidateTour(tour);

            _tourRepository.Add(tour);
        }

        // GET ALL
        public List<Tour> GetAll()
        {
            return _tourRepository.GetAll();
        }

        // GET BY ID
        public Tour? GetById(int id)
        {
            ValidateId(id);

            return _tourRepository.GetById(id);
        }

        // UPDATE
        public void Update(Tour tour)
        {
            ValidateId(tour.Id);

            var existingTour =
                _tourRepository.GetById(tour.Id);

            if (existingTour == null)
                throw new Exception("Tour not found.");

            ValidateTour(tour);

            int bookedSeats = _bookingRepository
                .GetByTourId(tour.Id)
                .Where(b => b.Status == BookingStatus.Active)
                .Sum(b => b.SeatCount);

            if (tour.Capacity < bookedSeats)
                throw new Exception(
                    $"Capacity cannot be less than " +
                    $"{bookedSeats} booked seats.");

            existingTour.Name = tour.Name;
            existingTour.Destination = tour.Destination;
            existingTour.StartDate = tour.StartDate;
            existingTour.Price = tour.Price;
            existingTour.Capacity = tour.Capacity;

            // Existing booking prices remain unchanged.

            _tourRepository.Update(existingTour);
        }

        // DELETE
        public void Delete(int id)
        {
            ValidateId(id);

            var tour = _tourRepository.GetById(id);

            if (tour == null)
                throw new Exception("Tour not found.");

            if (_bookingRepository.GetByTourId(id).Any())
                throw new Exception(
                    "Cannot delete a tour with bookings.");

            _tourRepository.Delete(id);
        }

        // SEARCH
        public List<Tour> SearchTours(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                throw new Exception(
                    "Search keyword is required.");

            return _tourRepository.SearchTours(
                keyword.Trim());
        }

        // FILTER
        public List<Tour> FilterTours(
            string? destination,
            decimal? minPrice,
            decimal? maxPrice,
            DateTime? startDate,
            DateTime? endDate,
            bool ascending)
        {
            if (minPrice < 0)
                throw new Exception(
                    "Minimum price cannot be negative.");

            if (maxPrice < 0)
                throw new Exception(
                    "Maximum price cannot be negative.");

            if (minPrice > maxPrice)
                throw new Exception(
                    "Minimum price cannot exceed maximum price.");

            if (startDate > endDate)
                throw new Exception("Invalid date range.");

            destination = string.IsNullOrWhiteSpace(destination)
                ? null
                : destination.Trim();

            return _tourRepository.FilterTours(
                destination,
                minPrice,
                maxPrice,
                startDate,
                endDate,
                ascending);
        }

        // AVAILABLE SEATS
        public int GetAvailableSeats(int tourId)
        {
            ValidateId(tourId);

            var tour =
                _tourRepository.GetById(tourId);

            if (tour == null)
                throw new Exception("Tour not found.");

            int bookedSeats = _bookingRepository
                .GetByTourId(tourId)
                .Where(b => b.Status == BookingStatus.Active)
                .Sum(b => b.SeatCount);

            return tour.Capacity - bookedSeats;
        }

        // MOST BOOKED TOURS
        public List<(string TourName, int BookedSeats)>
            GetMostBookedTours(int topCount)
        {
            if (topCount <= 0)
                throw new Exception(
                    "Top count must be positive.");

            return _tourRepository.GetMostBookedTours(
                topCount);
        }

        // ID VALIDATION
        private void ValidateId(int id)
        {
            if (id <= 0)
                throw new Exception(
                    "ID must be greater than zero.");
        }

        // TOUR VALIDATION
        private void ValidateTour(Tour tour)
        {
            ValidateTourText(tour.Name, "Tour name");

            ValidateTourText(
                tour.Destination, "Destination");

            tour.Name = tour.Name.Trim();
            tour.Destination = tour.Destination.Trim();

            if (tour.Price <= 0)
                throw new Exception(
                    "Price must be positive.");

            if (tour.Price > 9999999999999999.99m)
                throw new Exception(
                    "Price is too large.");

            if (decimal.Round(tour.Price, 2) != tour.Price)
                throw new Exception(
                    "Price cannot have more than two decimal places.");

            if (tour.Capacity <= 0)
                throw new Exception(
                    "Capacity must be positive.");

            if (tour.StartDate.Date < DateTime.Today)
                throw new Exception(
                    "Start date cannot be in the past.");
        }

        // TOUR TEXT VALIDATION
        private void ValidateTourText(
            string value,
            string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception(
                    $"{fieldName} is required.");

            if (value.Trim().Length > 100)
                throw new Exception(
                    $"{fieldName} cannot exceed 100 characters.");

            if (!value.Any(char.IsLetter))
                throw new Exception(
                    $"{fieldName} must contain letters.");
        }
    }
}