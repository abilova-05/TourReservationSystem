using TourReservation.Business.Interfaces;
using TourReservation.DataAccess.Entities;
using TourReservation.DataAccess.Enums;
using TourReservation.DataAccess.Interfaces;

namespace TourReservation.Business.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly ITourRepository _tourRepository;

        public BookingService(
            IBookingRepository bookingRepository,
            ITourRepository tourRepository)
        {
            _bookingRepository = bookingRepository;
            _tourRepository = tourRepository;
        }

        // CREATE
        public void Create(Booking booking)
        {
            ValidateBooking(booking);

            var tour = _tourRepository.GetById(booking.TourId)
                ?? throw new Exception("Tour not found.");

            booking.Status = BookingStatus.Active;

            ValidateCapacity(booking);

            booking.TotalPrice = ValidateTotalPrice(
                booking.SeatCount * tour.Price);

            booking.CreatedAt = DateTime.Now;
            booking.UpdatedDate = null;

            _bookingRepository.Add(booking);
        }

        // GET ALL
        public List<Booking> GetAll()
        {
            return _bookingRepository.GetAll();
        }

        // GET BY ID
        public Booking? GetById(int id)
        {
            ValidateId(id);

            return _bookingRepository.GetById(id);
        }

        // UPDATE
        public void Update(Booking booking)
        {
            ValidateId(booking.Id);

            var existingBooking =
                _bookingRepository.GetById(booking.Id)
                ?? throw new Exception("Booking not found.");

            if (existingBooking.Status == BookingStatus.Cancelled)
                throw new Exception(
                    "Cancelled bookings cannot be updated.");

            if (booking.TourId != existingBooking.TourId)
                throw new Exception(
                    "The tour of an existing booking cannot be changed.");

            ValidateBooking(booking);

            var tour = _tourRepository.GetById(
                existingBooking.TourId)
                ?? throw new Exception("Tour not found.");

            int oldSeatCount = existingBooking.SeatCount;
            int newSeatCount = booking.SeatCount;

            decimal oldTotalPrice = existingBooking.TotalPrice;
            decimal newTotalPrice = oldTotalPrice;

            int difference = newSeatCount - oldSeatCount;

            // CASE 1: Seat count increases
            if (difference > 0)
            {
                ValidateCapacity(booking, booking.Id);

                newTotalPrice = oldTotalPrice
                    + difference * tour.Price;
            }

            // CASE 2: Seat count decreases
            else if (difference < 0)
            {
                decimal averagePrice =
                    oldTotalPrice / oldSeatCount;

                int removedSeats =
                    oldSeatCount - newSeatCount;

                newTotalPrice = oldTotalPrice
                    - removedSeats * averagePrice;
            }

            // CASE 3: Seat count remains unchanged
            // Total price remains unchanged.

            newTotalPrice = ValidateTotalPrice(newTotalPrice);

            existingBooking.CustomerName = booking.CustomerName;
            existingBooking.SeatCount = newSeatCount;
            existingBooking.TotalPrice = newTotalPrice;
            existingBooking.UpdatedDate = DateTime.Now;

            // CreatedAt remains unchanged.

            _bookingRepository.Update(existingBooking);
        }

        // DELETE
        public void Delete(int id)
        {
            ValidateId(id);

            var booking = _bookingRepository.GetById(id);

            if (booking == null)
                throw new Exception("Booking not found.");

            _bookingRepository.Delete(id);
        }

        // GET BOOKINGS BY TOUR
        public List<Booking> GetBookingsByTour(int tourId)
        {
            ValidateId(tourId);

            if (_tourRepository.GetById(tourId) == null)
                throw new Exception("Tour not found.");

            return _bookingRepository.GetByTourId(tourId);
        }

        // SEARCH
        public List<Booking> SearchBookings(string customerName)
        {
            if (string.IsNullOrWhiteSpace(customerName))
                throw new Exception(
                    "Search keyword is required.");

            return _bookingRepository.SearchBookings(
                customerName.Trim());
        }

        // FILTER
        public List<Booking> FilterBookings(
            BookingStatus? status,
            DateTime? startDate,
            DateTime? endDate,
            bool ascending)
        {
            if (status.HasValue &&
                !Enum.IsDefined(typeof(BookingStatus), status.Value))
            {
                throw new Exception("Invalid booking status.");
            }

            if (startDate.HasValue &&
                endDate.HasValue &&
                startDate.Value > endDate.Value)
            {
                throw new Exception("Invalid date range.");
            }

            return _bookingRepository.FilterBookings(
                status,
                startDate,
                endDate,
                ascending);
        }

        // CANCEL
        public void CancelBooking(int bookingId)
        {
            ValidateId(bookingId);

            var booking =
                _bookingRepository.GetById(bookingId)
                ?? throw new Exception("Booking not found.");

            // Repeated cancellation does not change anything.
            if (booking.Status == BookingStatus.Cancelled)
                return;

            booking.Status = BookingStatus.Cancelled;
            booking.UpdatedDate = DateTime.Now;

            _bookingRepository.Update(booking);
        }

        // ID VALIDATION
        private void ValidateId(int id)
        {
            if (id <= 0)
                throw new Exception("ID must be positive.");
        }

        // BOOKING VALIDATION
        private void ValidateBooking(Booking booking)
        {
            ValidateId(booking.TourId);

            if (string.IsNullOrWhiteSpace(booking.CustomerName))
                throw new Exception(
                    "Customer name is required.");

            booking.CustomerName = booking.CustomerName.Trim();

            if (booking.CustomerName.Length > 100)
                throw new Exception(
                    "Customer name cannot exceed 100 characters.");

            if (booking.CustomerName.Any(char.IsDigit))
                throw new Exception(
                    "Customer name cannot contain numbers.");

            if (booking.SeatCount <= 0)
                throw new Exception(
                    "Seat count must be positive.");

            if (_tourRepository.GetById(booking.TourId) == null)
                throw new Exception("Tour not found.");
        }

        // TOTAL PRICE VALIDATION
        private decimal ValidateTotalPrice(decimal totalPrice)
        {
            totalPrice = decimal.Round(
                totalPrice,
                2,
                MidpointRounding.AwayFromZero);

            if (totalPrice < 0 ||
                totalPrice > 9999999999999999.99m)
            {
                throw new Exception("Invalid total price.");
            }

            return totalPrice;
        }

        // CAPACITY VALIDATION
        private void ValidateCapacity(
            Booking booking,
            int? excludedBookingId = null)
        {
            var tour =
                _tourRepository.GetById(booking.TourId)
                ?? throw new Exception("Tour not found.");

            int bookedSeats = _bookingRepository
                .GetByTourId(booking.TourId)
                .Where(b =>
                    b.Status == BookingStatus.Active &&
                    b.Id != excludedBookingId)
                .Sum(b => b.SeatCount);

            int availableSeats =
                tour.Capacity - bookedSeats;

            if (booking.SeatCount > availableSeats)
                throw new Exception(
                    $"Not enough seats. Available: {availableSeats}");
        }
    }
}