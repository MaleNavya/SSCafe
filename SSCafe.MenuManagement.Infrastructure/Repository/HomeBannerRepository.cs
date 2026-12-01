
using Microsoft.EntityFrameworkCore;
using SSCafe.UserManagement.Domain.Entities;
using SSCafe.UserManagement.Domain.Interfaces;
using SSCafe.UserManagement.Infrastructure.Data;

namespace SSCafe.UserManagement.Infrastructure.Repositories
{
    public class HomeBannerRepository : IHomeBannerRepository
    {
        private readonly AppDbContext _context;

        public HomeBannerRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<HomeBanner>> GetAllAsync()
        {
            return await _context.HomeBanners.ToListAsync();
        }

        public async Task<HomeBanner?> GetByIdAsync(int id)
        {
            return await _context.HomeBanners.FindAsync(id);
        }

        public async Task<HomeBanner> CreateAsync(HomeBanner banner)
        {
            await _context.HomeBanners.AddAsync(banner);
            await _context.SaveChangesAsync();

            return banner;
        }

        public async Task<HomeBanner?> UpdateAsync(int id, HomeBanner banner)
        {
            var existingBanner = await _context.HomeBanners.FindAsync(id);

            if (existingBanner == null)
                return null;

            existingBanner.Heading = banner.Heading;
            existingBanner.SubHeading = banner.SubHeading;
            existingBanner.ButtonText = banner.ButtonText;
            existingBanner.ButtonLink = banner.ButtonLink;
            existingBanner.BackgroundImage = banner.BackgroundImage;
            existingBanner.CoffeeImage = banner.CoffeeImage;

            await _context.SaveChangesAsync();

            return existingBanner;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var banner = await _context.HomeBanners.FindAsync(id);

            if (banner == null)
                return false;

            _context.HomeBanners.Remove(banner);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
