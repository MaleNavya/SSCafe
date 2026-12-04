using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController : ControllerBase
    {
        private readonly ReviewService _reviewService;

        public ReviewController(ReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        // GET: api/Review
        [HttpGet]
        public async Task<IActionResult> GetAllReviews()
        {
            var reviews = await _reviewService.GetAllReviewsAsync();

            return Ok(reviews);
        }

        // GET: api/Review/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetReviewById(int id)
        {
            var review = await _reviewService.GetReviewByIdAsync(id);

            if (review == null)
                return NotFound("Review not found.");

            return Ok(review);
        }

        // POST: api/Review
        [HttpPost]
        public async Task<IActionResult> AddReview([FromBody] ReviewDto dto)
        {
            var review = await _reviewService.AddReviewAsync(dto);

            return CreatedAtAction(
                nameof(GetReviewById),
                new { id = review.Id },
                review
            );
        }

        // PUT: api/Review/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateReview(
            int id,
            [FromBody] ReviewDto dto)
        {
            var review = await _reviewService.UpdateReviewAsync(id, dto);

            if (review == null)
                return NotFound("Review not found.");

            return Ok(review);
        }

        // DELETE: api/Review/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var result = await _reviewService.DeleteReviewAsync(id);

            if (!result)
                return NotFound("Review not found.");

            return Ok("Review deleted successfully.");
        }
    }
}