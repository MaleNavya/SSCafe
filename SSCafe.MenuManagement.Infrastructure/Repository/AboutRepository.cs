using Microsoft.EntityFrameworkCore;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.UserManagement.Infrastructure.Data;

namespace SSCafe.MenuManagement.Infrastructure.Repositories
{
    public class AboutRepository : IAboutRepository
    {
        private readonly AppDbContext _context;

        public AboutRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<About>> GetAllAsync()
        {
            return await _context.Abouts.ToListAsync();
        }

        public async Task<About> GetByIdAsync(int id)
        {
            return await _context.Abouts.FindAsync(id);
        }

        public async Task<About> AddAsync(About about)
        {
            _context.Abouts.Add(about);
            await _context.SaveChangesAsync();
            return about;
        }

        public async Task<About> UpdateAsync(About about)
        {
            _context.Abouts.Update(about);
            await _context.SaveChangesAsync();
            return about;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var about = await _context.Abouts.FindAsync(id);

            if (about == null)
                return false;

            _context.Abouts.Remove(about);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}