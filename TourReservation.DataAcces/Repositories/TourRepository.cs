using TourReservation.DataAccess.Context;
using TourReservation.DataAccess.Entities;
using TourReservation.DataAccess.Interfaces;
using TourReservation.DataAccess.Enums;

namespace TourReservation.DataAccess.Repositories
{
    public class TourRepository : ITourRepository
    {
        private readonly AppDbContext _context;

        public TourRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Tour> GetAll()
        {
            return _context.Tours.ToList();
        }

        public Tour? GetById(int id)
        {
            return _context.Tours.Find(id);
        }

        public void Add(Tour tour)
        {
            _context.Tours.Add(tour);
            _context.SaveChanges();
        }

        public void Update(Tour tour)
        {
            _context.Tours.Update(tour);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var tour = GetById(id);

            if (tour != null)
            {
                _context.Tours.Remove(tour);
                _context.SaveChanges();
            }
        }
        public List<Tour> SearchTours(string keyword)
        {
            return _context.Tours
                .Where(t => t.Name.Contains(keyword)
                         || t.Destination.Contains(keyword))
                .ToList();
        }
        public List<Tour> FilterTours(
    string? destination,
    decimal? minPrice,
    decimal? maxPrice,
    DateTime? startDate,
    DateTime? endDate,
    bool ascending)
        {
            var query = _context.Tours.AsQueryable();

            if (!string.IsNullOrWhiteSpace(destination))
                query = query.Where(t =>
                    t.Destination.Contains(destination));

            if (minPrice.HasValue)
                query = query.Where(t => t.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(t => t.Price <= maxPrice.Value);

            if (startDate.HasValue)
                query = query.Where(t =>
                    t.StartDate >= startDate.Value.Date);

            if (endDate.HasValue)
                query = query.Where(t =>
                    t.StartDate < endDate.Value.Date.AddDays(1));

            query = ascending
                ? query.OrderBy(t => t.Price)
                : query.OrderByDescending(t => t.Price);

            return query.ToList();
        }
        public List<(string TourName, int BookedSeats)>
    GetMostBookedTours(int topCount)
        {
            return _context.Tours
                .Select(t => new
                {
                    TourName = t.Name,
                    BookedSeats = t.Bookings
                        .Where(b => b.Status == BookingStatus.Active)
                        .Sum(b => b.SeatCount)
                })
                .OrderByDescending(t => t.BookedSeats)
                .Take(topCount)
                .ToList()
                .Select(t => (t.TourName, t.BookedSeats))
                .ToList();
        }
    }
}