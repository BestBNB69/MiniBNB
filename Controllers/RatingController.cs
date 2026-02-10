using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniBNB.Dtos.Ratings.Request;
using MiniBNB.Dtos.Ratings.Response;
using MiniBNB.Services;

namespace MiniBNB.Controllers
{
    [ApiController]
    [Route("api/ratings")]
    [Authorize]
    public class RatingsController : ControllerBase
    {
        private readonly RatingService _ratingService;

        public RatingsController(RatingService ratingService)
        {
            _ratingService = ratingService;
        }


        [HttpPost("comment")]
        public async Task<ActionResult<GetLisitngCommentsResponse>> CreateRatedComment(
            [FromBody] CreateRatedCommentRequest request)
        {
            var result = await _ratingService.CreateRatedCommentAsync(request);
            return Ok(result);
        }


        [HttpPost("comment/reply")]
        public async Task<ActionResult<GetLisitngCommentsResponse>> CreateReply(
            [FromBody] CreateReplyCommentRequest request)
        {
            var result = await _ratingService.CreateReplyAsync(request);
            return Ok(result);
        }


        [HttpGet("listing/{listingId:guid}")]
        [AllowAnonymous] 
        public async Task<ActionResult<ListingCommentsWithAverageResponse>> GetListingComments(
            Guid listingId)
        {
            var result = await _ratingService.GetCommentsForListingAsync(listingId);
            return Ok(result);
        }
    }
}
