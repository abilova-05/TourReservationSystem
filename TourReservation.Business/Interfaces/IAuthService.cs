using TourReservation.DataAccess.Entities;

namespace TourReservation.Business.Interfaces
{
    public interface IAuthService
    {
        void Register(
            string fullName,
            string email,
            string password,
            string confirmPassword);

        User Login(string email, string password);

        void ValidateFullName(string fullName);

        void ValidateEmail(string email);

        void ValidatePassword(string password);

        void ValidateConfirmPassword(
            string password,
            string confirmPassword);
        void ValidateLoginEmail(string email);
        void ValidateLoginPassword(string password);
    }
}