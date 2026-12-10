using Microsoft.EntityFrameworkCore;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.UserManagement.Domain.Entities;

namespace SSCafe.UserManagement.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Menu> Menus => Set<Menu>();
        public DbSet<HomeBanner> HomeBanners => Set<HomeBanner>();
        public DbSet<HeroBanner> HeroBanners => Set<HeroBanner>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<About> Abouts => Set<About>();
        public DbSet<AboutFeature> AboutFeatures => Set<AboutFeature>();
        public DbSet<BookATable> BookATables => Set<BookATable>();
    }
}