using TourReservation.DataAccess.Entities;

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
    }
}