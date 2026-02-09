using MiniBNB.Models;
using System;

namespace MiniBNB.Dtos.Listing.ListingResponse
{
    public class ImagesDTO
    {
        public Guid Id { get; set; }

        public string ImageUrl { get; set; } = null!;

        public bool IsCover { get; set; }  // main image

        public int Order { get; set; }  // ordering in gallery

    }
}