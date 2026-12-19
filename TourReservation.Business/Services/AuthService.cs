using System.Net.Mail;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using TourReservation.Business.Interfaces;
using TourReservation.DataAccess.Entities;
using TourReservation.DataAccess.Interfaces;

namespace TourReservation.Business.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public void Register(
            string fullName,
            string email,
            string password,
            string confirmPassword)
        {
            fullName = fullName.Trim();
            email = email.Trim().ToLowerInvariant();

            ValidateFullName(fullName);
            ValidateEmail(email);
            ValidatePassword(password);
            ValidateConfirmPassword(password, confirmPassword);

            var user = new User
            {
                FullName = fullName,
                Email = email,
                PasswordHash = HashPassword(password)
            };

            _userRepository.Add(user);
        }

        public User Login(string email, string password)
        {
            email = email.Trim().ToLowerInvariant();

            var user = _userRepository.GetByEmail(email);

            if (user == null ||
                !VerifyPassword(password, user.PasswordHash))
            {
                throw new Exception(
                    "E-poçt və ya şifrə yanlışdır.");
            }

            return user;
        }

        public void ValidateFullName(string fullName)
        {
            fullName = fullName.Trim();

            if (string.IsNullOrWhiteSpace(fullName))
                throw new Exception("Full name is required.");

            if (fullName.Length > 100)
                throw new Exception(
                    "Full name cannot exceed 100 characters.");

            if (!Regex.IsMatch(fullName,
                @"^\p{L}+(?:[-'’]\p{L}+)*(?: +\p{L}+(?:[-'’]\p{L}+)*)+$"))
            {
                throw new Exception(
                    "Enter a valid first name and surname.");
            }
        }

        public void ValidateEmail(string email)
        {
            email = email.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Email is required.");

            if (!MailAddress.TryCreate(email, out var address)
                || address.Address != email
                || !address.Host.Contains('.'))
            {
                throw new Exception("Invalid email format.");
            }

            if (_userRepository.ExistsByEmail(email))
                throw new Exception("Email already exists.");
        }

        public void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("Password is required.");

            if (password.Length < 8)
                throw new Exception(
                    "Password must contain at least 8 characters.");

            if (!password.Any(char.IsUpper))
                throw new Exception(
                    "Password must contain an uppercase letter.");

            if (!password.Any(char.IsLower))
                throw new Exception(
                    "Password must contain a lowercase letter.");

            if (!password.Any(char.IsDigit))
                throw new Exception(
                    "Password must contain a digit.");

            if (!password.Any(c =>
                char.IsPunctuation(c) || char.IsSymbol(c)))
            {
                throw new Exception(
                    "Password must contain a special character.");
            }
        }

        public void ValidateConfirmPassword(
            string password,
            string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(confirmPassword))
                throw new Exception(
                    "Confirm password is required.");

            if (password != confirmPassword)
                throw new Exception(
                    "Passwords do not match.");
        }

        private string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                600000,
                HashAlgorithmName.SHA256,
                32);

            return Convert.ToBase64String(salt)
                + ":" + Convert.ToBase64String(hash);
        }

        private bool VerifyPassword(
            string password,
            string storedHash)
        {
            var parts = storedHash.Split(':');

            if (parts.Length != 2)
                return false;

            try
            {
                byte[] salt =
                    Convert.FromBase64String(parts[0]);

                byte[] originalHash =
                    Convert.FromBase64String(parts[1]);

                byte[] newHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    600000,
                    HashAlgorithmName.SHA256,
                    32);

                return CryptographicOperations.FixedTimeEquals(
                    originalHash, newHash);
            }
            catch (FormatException)
            {
                return false;
            }
        }
        public void ValidateLoginEmail(string email)
        {
            email = email.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Email is required.");

            if (!MailAddress.TryCreate(email, out var address)
                || address.Address != email
                || !address.Host.Contains('.'))
            {
                throw new Exception("Invalid email format.");
            }
        }

        public void ValidateLoginPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("Password is required.");
        }
    }
}