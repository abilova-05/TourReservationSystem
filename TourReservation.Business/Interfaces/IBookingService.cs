using TourReservation.DataAccess.Entities;
using TourReservation.DataAccess.Enums;

namespace TourReservation.Business.Interfaces
{
    public interface IBookingService
    {
        void Create(Booking booking);
        List<Booking> GetAll();
        Booking? GetById(int id);
        void Update(Booking booking);
        void Delete(int id);

        List<Booking> GetBookingsByTour(int tourId);

        List<Booking> SearchBookings(string customerName);

        List<Booking> FilterBookings(
            BookingStatus? status,
            DateTime? startDate,
            DateTime? endDate,
            bool ascending);

        void CancelBooking(int bookingId);
    }
}