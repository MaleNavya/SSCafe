using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.UserManagement.Infrastructure.Data;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class HeroBannerRepository : IHeroBanner
    {
        private readonly AppDbContext _context;

        public HeroBannerRepository(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL
        public IEnumerable<HeroBanner> GetAllHeroBanners()
        {
            return _context.HeroBanners
                .OrderBy(x => x.Id)
                .ToList();
        }

        // GET BY ID
        public HeroBanner? GetHeroBannerById(int heroBannerId)
        {
            return _context.HeroBanners.Find(heroBannerId);
        }

        // ADD
        public void AddHeroBanner(HeroBanner heroBanner)
        {
            _context.HeroBanners.Add(heroBanner);

            _context.SaveChanges();
        }

        // UPDATE
        public void UpdateHeroBanner(HeroBanner heroBanner)
        {
            _context.HeroBanners.Update(heroBanner);

            _context.SaveChanges();
        }

        // DELETE
        public void DeleteHeroBanner(int heroBannerId)
        {
            var heroBanner = _context.HeroBanners
                .Find(heroBannerId);

            if (heroBanner == null)
                return;

            _context.HeroBanners.Remove(heroBanner);

            _context.SaveChanges();
        }
    }
}