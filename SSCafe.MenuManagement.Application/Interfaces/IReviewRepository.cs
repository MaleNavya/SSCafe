using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Domain.Interfaces
{
    public interface IReviewRepository
    {
        Task<List<Review>> GetAllReviewsAsync();

        Task<Review?> GetReviewByIdAsync(int id);

        Task<Review> AddReviewAsync(Review review);

        Task<Review?> UpdateReviewAsync(int id, Review updatedReview);

        Task<bool> DeleteReviewAsync(int id);
    }
}