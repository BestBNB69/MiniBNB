using System;

namespace MiniBNB.Models
{
    public class ListingImages
    {
        public Guid Id { get; set; }

        public Guid ListingId { get; set; }
        public Listings Listing { get; set; } = null!;

        public string ImageUrl { get; set; } = null!;

        public bool IsCover { get; set; }  // main image

        public int Order { get; set; }     // ordering in gallery

        public DateTime CreatedAt { get; set; }
    }
}