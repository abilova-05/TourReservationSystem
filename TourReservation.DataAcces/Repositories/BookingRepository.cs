using Microsoft.EntityFrameworkCore;
using TourReservation.DataAccess.Context;
using TourReservation.DataAccess.Entities;
using TourReservation.DataAccess.Interfaces;
using TourReservation.DataAccess.Enums;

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
        public List<Booking> SearchBookings(string customerName)
        {
            return _context.Bookings
                .Include(b => b.Tour)
                .Where(b => b.CustomerName.Contains(customerName))
                .ToList();
        }

        public List<Booking> FilterBookings(
            BookingStatus? status,
            DateTime? startDate,
            DateTime? endDate,
            bool ascending)
        {
            var query = _context.Bookings
                .Include(b => b.Tour)
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(b => b.Status == status.Value);

            if (startDate.HasValue)
                query = query.Where(b =>
                    b.CreatedAt >= startDate.Value.Date);

            if (endDate.HasValue)
                query = query.Where(b =>
                    b.CreatedAt < endDate.Value.Date.AddDays(1));

            query = ascending
                ? query.OrderBy(b => b.SeatCount)
                : query.OrderByDescending(b => b.SeatCount);

            return query.ToList();
        }
    }
}