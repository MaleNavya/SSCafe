
using SSCafe.UserManagement.Domain.Entities;

namespace SSCafe.UserManagement.Domain.Interfaces
{
    public interface IHomeBannerRepository
    {
        Task<List<HomeBanner>> GetAllAsync();

        Task<HomeBanner?> GetByIdAsync(int id);

        Task<HomeBanner> CreateAsync(HomeBanner banner);

        Task<HomeBanner?> UpdateAsync(int id, HomeBanner banner);

        Task<bool> DeleteAsync(int id);
    }
}
