using Microsoft.EntityFrameworkCore;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.UserManagement.Infrastructure.Data;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class AboutFeatureRepository : IAboutFeatureRepository
    {
        private readonly AppDbContext _context;

        public AboutFeatureRepository(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL
        public async Task<IEnumerable<AboutFeature>> GetAllAsync()
        {
            return await _context.AboutFeatures
                .AsNoTracking()
                .ToListAsync();
        }

        // GET BY ID
        public async Task<AboutFeature> GetByIdAsync(int id)
        {
            return await _context.AboutFeatures
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // GET BY ABOUT ID
        public async Task<IEnumerable<AboutFeature>> GetByAboutIdAsync(int aboutId)
        {
            return await _context.AboutFeatures
                .AsNoTracking()
                .Where(x => x.AboutId == aboutId)
                .ToListAsync();
        }

        // CREATE
        public async Task<AboutFeature> AddAsync(AboutFeature feature)
        {
            await _context.AboutFeatures.AddAsync(feature);

            await _context.SaveChangesAsync();

            return feature;
        }

        // UPDATE
        public async Task<AboutFeature> UpdateAsync(AboutFeature feature)
        {
            _context.AboutFeatures.Update(feature);

            await _context.SaveChangesAsync();

            return feature;
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            var feature = await _context.AboutFeatures
                .FirstOrDefaultAsync(x => x.Id == id);

            if (feature == null)
                return false;

            _context.AboutFeatures.Remove(feature);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}