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

        public void Create(Tour tour)
        {
            ValidateTour(tour);
            _tourRepository.Add(tour);
        }

        public List<Tour> GetAll()
        {
            return _tourRepository.GetAll();
        }

        public Tour? GetById(int id)
        {
            return _tourRepository.GetById(id);
        }

        public void Update(Tour tour)
        {
            var existingTour = _tourRepository.GetById(tour.Id);

            if (existingTour == null)
                throw new Exception("Tour not found.");

            ValidateTour(tour);

            int bookedSeats = _bookingRepository
                .GetByTourId(tour.Id)
                .Where(b => b.Status == BookingStatus.Active)
                .Sum(b => b.SeatCount);

            if (tour.Capacity < bookedSeats)
                throw new Exception(
                    "Capacity cannot be less than booked seats.");

            existingTour.Name = tour.Name;
            existingTour.Destination = tour.Destination;
            existingTour.StartDate = tour.StartDate;
            existingTour.Price = tour.Price;
            existingTour.Capacity = tour.Capacity;

            _tourRepository.Update(existingTour);
        }

        public void Delete(int id)
        {
            var tour = _tourRepository.GetById(id);

            if (tour == null)
                throw new Exception("Tour not found.");

            if (_bookingRepository.GetByTourId(id).Any())
                throw new Exception(
                    "Cannot delete a tour with bookings.");

            _tourRepository.Delete(id);
        }

        private void ValidateTour(Tour tour)
        {
            if (string.IsNullOrWhiteSpace(tour.Name))
                throw new Exception("Tour name is required.");

            if (string.IsNullOrWhiteSpace(tour.Destination))
                throw new Exception("Destination is required.");

            if (tour.Price <= 0)
                throw new Exception("Price must be positive.");

            if (tour.Capacity <= 0)
                throw new Exception("Capacity must be positive.");

            if (tour.StartDate.Date < DateTime.Today)
                throw new Exception(
                    "Start date cannot be in the past.");
        }
        public List<Tour> SearchTours(string keyword)
        {
            return _tourRepository.SearchTours(keyword.Trim());
        }

        public List<Tour> FilterTours(
            string? destination,
            decimal? minPrice,
            decimal? maxPrice,
            DateTime? startDate,
            DateTime? endDate,
            bool ascending)
        {
            if (minPrice > maxPrice)
                throw new Exception("Invalid price range.");

            if (startDate > endDate)
                throw new Exception("Invalid date range.");

            return _tourRepository.FilterTours(
                destination,
                minPrice,
                maxPrice,
                startDate,
                endDate,
                ascending);
        }

        public int GetAvailableSeats(int tourId)
        {
            var tour = _tourRepository.GetById(tourId);

            if (tour == null)
                throw new Exception("Tour not found.");

            int bookedSeats = _bookingRepository
                .GetByTourId(tourId)
                .Where(b => b.Status == BookingStatus.Active)
                .Sum(b => b.SeatCount);

            return tour.Capacity - bookedSeats;
        }

        public List<(string TourName, int BookedSeats)>
            GetMostBookedTours(int topCount)
        {
            if (topCount <= 0)
                throw new Exception("Top count must be positive.");

            return _tourRepository.GetMostBookedTours(topCount);
        }
    }
}