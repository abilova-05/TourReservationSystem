using TourReservation.DataAccess.Entities;

namespace TourReservation.Business.Interfaces
{
    public interface ITourService
    {
        void Create(Tour tour);
        List<Tour> GetAll();
        Tour? GetById(int id);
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

        int GetAvailableSeats(int tourId);

        List<(string TourName, int BookedSeats)>
            GetMostBookedTours(int topCount);
    }
}