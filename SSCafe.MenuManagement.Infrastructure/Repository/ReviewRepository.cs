using Microsoft.EntityFrameworkCore;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Domain.Interfaces;
using SSCafe.UserManagement.Infrastructure.Data;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly AppDbContext _context;

        public ReviewRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Review>> GetAllReviewsAsync()
        {
            return await _context.Reviews.ToListAsync();
        }

        public async Task<Review?> GetReviewByIdAsync(int id)
        {
            return await _context.Reviews.FindAsync(id);
        }

        public async Task<Review> AddReviewAsync(Review review)
        {
            _context.Reviews.Add(review);

            await _context.SaveChangesAsync();

            return review;
        }

        public async Task<Review?> UpdateReviewAsync(int id, Review updatedReview)
        {
            var review = await _context.Reviews.FindAsync(id);

            if (review == null)
                return null;

            review.UserName = updatedReview.UserName;
            review.UserImagePath = updatedReview.UserImagePath;
            review.Comment = updatedReview.Comment;
            review.Rating = updatedReview.Rating;

            await _context.SaveChangesAsync();

            return review;
        }

        public async Task<bool> DeleteReviewAsync(int id)
        {
            var review = await _context.Reviews.FindAsync(id);

            if (review == null)
                return false;

            _context.Reviews.Remove(review);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}