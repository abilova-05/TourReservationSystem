using TourReservation.DataAccess.Entities;
using TourReservation.DataAccess.Enums;

namespace TourReservation.DataAccess.Interfaces
{
    public interface IBookingRepository
    {
        List<Booking> GetAll();
        Booking? GetById(int id);
        List<Booking> GetByTourId(int tourId);
        void Add(Booking booking);
        void Update(Booking booking);
        void Delete(int id);
        List<Booking> SearchBookings(string customerName);

        List<Booking> FilterBookings(
            BookingStatus? status,
            DateTime? startDate,
            DateTime? endDate,
            bool ascending);
    }
}