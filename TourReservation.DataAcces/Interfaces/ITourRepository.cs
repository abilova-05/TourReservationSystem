using TourReservation.DataAccess.Entities;

namespace TourReservation.DataAccess.Interfaces
{
    public interface ITourRepository
    {
        List<Tour> GetAll();
        Tour? GetById(int id);
        void Add(Tour tour);
        void Update(Tour tour);
        void Delete(int id);
    }
}