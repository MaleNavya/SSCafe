
using SSCafe.UserManagement.Domain.Entities;
using SSCafe.UserManagement.Domain.Interfaces;

namespace SSCafe.UserManagement.Application.Services
{
    public class HomeBannerService : IHomeBannerRepository
    {
        private readonly IHomeBannerRepository _repository;

        public HomeBannerService(IHomeBannerRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<HomeBanner>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<HomeBanner?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<HomeBanner> CreateAsync(HomeBanner banner)
        {
            return await _repository.CreateAsync(banner);
        }

        public async Task<HomeBanner?> UpdateAsync(int id, HomeBanner banner)
        {
            return await _repository.UpdateAsync(id, banner);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
