namespace MiniBNB.DTOs.Bookings
{
    public class CancelBookingResponse
    {
        public Guid BookingId { get; set; }

        public string Status { get; set; } = "Cancelled";

        public DateTime CancelledAt { get; set; }
    }
}
