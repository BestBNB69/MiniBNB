using System;
namespace MiniBNB.Models
{
    public class Bookings
    {
        public Guid Id { get; set; }

        public Guid ListingId { get; set; }
        public Listings Listing { get; set; } = null!;

        public Guid UserId { get; set; }
        public Users User { get; set; } = null!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public Status Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int? Rating { get; set; }
    }
    public enum Status
    {
        Pending,
        Confirmed,
        Cancelled,
        Completed
    }
}