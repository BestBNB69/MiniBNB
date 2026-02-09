using Microsoft.EntityFrameworkCore;
using MiniBNB.Dtos.Ratings.Request;
using MiniBNB.Dtos.Ratings.Response;
using MiniBNB.Models;
using Models.AppDbContext;

namespace MiniBNB.Services
{
    public class RatingService
    {
        private readonly AppDbContext _db;
        private readonly ListingService _listingService;

        public RatingService(AppDbContext db, ListingService listingService)
        {
            _db = db;
            _listingService = listingService;
        }

        // ==================================
        // Create a top-level rated comment
        // ==================================
        public async Task<GetLisitngCommentsResponse> CreateRatedCommentAsync(CreateRatedCommentRequest request)
        {
            // Extract user ID from token
            Guid userId = Guid.Parse(_listingService.GetUserIdFromToken());

            // Only users with a completed booking can comment
            var hasCompletedBooking = await _db.Bookings.AnyAsync(b =>
                b.ListingId == request.ListingId &&
                b.UserId == userId &&
                b.Status == Status.Completed
            );

            if (!hasCompletedBooking)
                throw new InvalidOperationException("You can only comment after completing a booking.");

            // Only one top-level comment per user per listing
            var existingComment = await _db.Comments
                .AnyAsync(c => c.ListingId == request.ListingId &&
                               c.UserId == userId &&
                               c.ParentCommentId == null);

            if (existingComment)
                throw new InvalidOperationException("You have already left a review for this listing.");

            // 1️⃣ Create top-level comment
            var comment = new Comments
            {
                Id = Guid.NewGuid(),
                ListingId = request.ListingId,
                UserId = userId,
                Content = request.Content,
                CreatedAt = DateTime.UtcNow,
                ParentCommentId = null
            };
            _db.Comments.Add(comment);

            // 2️⃣ Store rating in Ratings table
            var rating = new Ratings
            {
                Id = Guid.NewGuid(),
                ListingId = request.ListingId,
                UserId = userId,
                Score = request.Score
            };
            _db.Ratings.Add(rating);

            await _db.SaveChangesAsync();

            return new GetLisitngCommentsResponse
            {
                Id = comment.Id,
                UserId = comment.UserId,
                Content = comment.Content,
                Score = rating.Score,
                ParentCommentId = comment.ParentCommentId,
                CreatedAt = comment.CreatedAt,
                Replies = new List<GetLisitngCommentsResponse>()
            };
        }

        // ==================================
        // Create a reply to a comment
        // ==================================
        public async Task<GetLisitngCommentsResponse> CreateReplyAsync(CreateReplyCommentRequest request)
        {
            Guid userId = Guid.Parse(_listingService.GetUserIdFromToken());

            var parentComment = await _db.Comments
                .FirstOrDefaultAsync(c => c.Id == request.ParentCommentId);

            if (parentComment == null)
                throw new KeyNotFoundException("Parent comment not found.");

            if (parentComment.ListingId != request.ListingId)
                throw new InvalidOperationException("Reply must belong to the same listing as the parent comment.");

            var reply = new Comments
            {
                Id = Guid.NewGuid(),
                ListingId = request.ListingId,
                UserId = userId,
                Content = request.Content,
                CreatedAt = DateTime.UtcNow,
                ParentCommentId = request.ParentCommentId
            };

            _db.Comments.Add(reply);
            await _db.SaveChangesAsync();

            return new GetLisitngCommentsResponse
            {
                Id = reply.Id,
                UserId = reply.UserId,
                Content = reply.Content,
                Score = null, // replies do not have scores
                ParentCommentId = reply.ParentCommentId,
                CreatedAt = reply.CreatedAt,
                Replies = new List<GetLisitngCommentsResponse>()
            };
        }

        // ==================================
        // Get all comments for a listing, nested with average rating
        // ==================================
        public async Task<ListingCommentsWithAverageResponse> GetCommentsForListingAsync(Guid listingId)
        {
            // 1️⃣ Get average rating from Ratings table
            var averageRating = await _db.Ratings
                .Where(r => r.ListingId == listingId)
                .AverageAsync(r => (double?)r.Score) ?? 0.0;

            // 2️⃣ Get all comments for the listing
            var comments = await _db.Comments
                .Where(c => c.ListingId == listingId)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();

            // 3️⃣ Preload all ratings for top-level comments to avoid N+1 queries
            var topLevelUserIds = comments
                .Where(c => c.ParentCommentId == null)
                .Select(c => c.UserId)
                .ToList();

            var ratingsDict = await _db.Ratings
                .Where(r => r.ListingId == listingId && topLevelUserIds.Contains(r.UserId))
                .ToDictionaryAsync(r => r.UserId, r => r.Score);

            // 4️⃣ Build dictionary for nesting
            var commentDict = comments.ToDictionary(c => c.Id, c => new GetLisitngCommentsResponse
            {
                Id = c.Id,
                UserId = c.UserId,
                Content = c.Content,
                Score = c.ParentCommentId == null ? ratingsDict.GetValueOrDefault(c.UserId) : (int?)null,
                ParentCommentId = c.ParentCommentId,
                CreatedAt = c.CreatedAt,
                Replies = new List<GetLisitngCommentsResponse>()
            });

            // 5️⃣ Build nested replies
            var topLevelComments = new List<GetLisitngCommentsResponse>();
            foreach (var comment in commentDict.Values)
            {
                if (comment.ParentCommentId.HasValue)
                {
                    if (commentDict.TryGetValue(comment.ParentCommentId.Value, out var parent))
                    {
                        parent.Replies.Add(comment);
                    }
                }
                else
                {
                    topLevelComments.Add(comment);
                }
            }

            return new ListingCommentsWithAverageResponse
            {
                ListingId = listingId,
                AverageRating = averageRating,
                Comments = topLevelComments
            };
        }
    }
}
