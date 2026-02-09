namespace MiniBNB.DTOs.Bookings
{
    public class CreateBookingResponse
    {
        public Guid Id { get; set; }

        public Guid ListingId { get; set; }

        public Guid UserId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string Status { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
    }
}
