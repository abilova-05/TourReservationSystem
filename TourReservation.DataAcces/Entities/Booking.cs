using TourReservation.DataAccess.Enums;

namespace TourReservation.DataAccess.Entities
{
    public class Booking
    {
        public int Id { get; set; }

        public int TourId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public int SeatCount { get; set; }

        public decimal TotalPrice { get; set; }

        public BookingStatus Status { get; set; }
            = BookingStatus.Active;

        public DateTime CreatedAt { get; set; }
            = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }

        public Tour Tour { get; set; } = null!;
    }
}