using MiniBNB.Dtos.Ratings.Response;

namespace MiniBNB.Dtos.Ratings.Response
    {
        public class ListingCommentsWithAverageResponse
        {
            public Guid ListingId { get; set; }

            public double AverageRating { get; set; }

            public List<GetLisitngCommentsResponse> Comments { get; set; } = new();
        }
    }


