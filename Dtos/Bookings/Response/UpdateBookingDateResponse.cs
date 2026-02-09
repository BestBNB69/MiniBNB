namespace MiniBNB.DTOs.Bookings
{
    public class UpdateBookingResponse
    {
        public Guid BookingId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Status { get; set; } = null!;

        public DateTime UpdatedAt { get; set; }
    }
}
