using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Domain.Interfaces;

namespace SSCafe.MenuManagement.Application.Services
{
    public class ReviewService
    {
        private readonly IReviewRepository _reviewRepository;

        public ReviewService(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task<IEnumerable<ReviewDto>> GetAllReviewsAsync()
        {
            var reviews = await _reviewRepository.GetAllReviewsAsync();

            return reviews.Select(MapToDto).ToList();
        }

        public async Task<ReviewDto?> GetReviewByIdAsync(int id)
        {
            var review = await _reviewRepository.GetReviewByIdAsync(id);

            return review == null ? null : MapToDto(review);
        }

        public async Task<ReviewDto> AddReviewAsync(ReviewDto dto)
        {
            var review = new Review
            {
                UserName = dto.UserName,
                UserImagePath = dto.UserImagePath,
                Comment = dto.Comment,
                Rating = dto.Rating
            };

            var result = await _reviewRepository.AddReviewAsync(review);

            return MapToDto(result);
        }

        public async Task<ReviewDto?> UpdateReviewAsync(int id, ReviewDto dto)
        {
            var updatedReview = new Review
            {
                UserName = dto.UserName,
                UserImagePath = dto.UserImagePath,
                Comment = dto.Comment,
                Rating = dto.Rating
            };

            var result = await _reviewRepository.UpdateReviewAsync(id, updatedReview);

            return result == null ? null : MapToDto(result);
        }

        public async Task<bool> DeleteReviewAsync(int id)
        {
            return await _reviewRepository.DeleteReviewAsync(id);
        }

        private static ReviewDto MapToDto(Review review)
        {
            return new ReviewDto
            {
                Id = review.Id,
                UserName = review.UserName,
                UserImagePath = review.UserImagePath,
                Comment = review.Comment,
                Rating = review.Rating
            };
        }
    }
}