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
        List<Tour> SearchTours(string keyword);
        List<Tour> FilterTours(
            string? destination,
            decimal? minPrice,
            decimal? maxPrice,
            DateTime? startDate,
            DateTime? endDate,
            bool ascending);

        List<(string TourName, int BookedSeats)>
            GetMostBookedTours(int topCount);
    }

}