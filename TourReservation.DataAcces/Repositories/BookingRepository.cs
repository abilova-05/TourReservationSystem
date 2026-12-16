using Microsoft.EntityFrameworkCore;
using TourReservation.DataAccess.Context;
using TourReservation.DataAccess.Entities;
using TourReservation.DataAccess.Interfaces;

namespace TourReservation.DataAccess.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly AppDbContext _context;

        public BookingRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Booking> GetAll()
        {
            return _context.Bookings
                .Include(b => b.Tour)
                .ToList();
        }

        public Booking? GetById(int id)
        {
            return _context.Bookings
                .Include(b => b.Tour)
                .FirstOrDefault(b => b.Id == id);
        }

        public List<Booking> GetByTourId(int tourId)
        {
            return _context.Bookings
                .Where(b => b.TourId == tourId)
                .ToList();
        }

        public void Add(Booking booking)
        {
            _context.Bookings.Add(booking);
            _context.SaveChanges();
        }

        public void Update(Booking booking)
        {
            _context.Bookings.Update(booking);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var booking = GetById(id);

            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                _context.SaveChanges();
            }
        }
    }
}