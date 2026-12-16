using TourReservation.DataAccess.Context;
using TourReservation.DataAccess.Entities;
using TourReservation.DataAccess.Interfaces;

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
    }
}