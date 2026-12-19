using TourReservation.DataAccess.Entities;

namespace TourReservation.DataAccess.Interfaces
{
    public interface IUserRepository
    {
        User? GetById(int id);

        User? GetByEmail(string email);

        void Add(User user);

        bool ExistsByEmail(string email);
    }
}