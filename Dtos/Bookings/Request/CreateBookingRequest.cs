namespace MiniBNB.DTOs.Bookings
{
    public class CreateBookingRequest
    {
        public Guid ListingId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }
}
