using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Interfaces
{
    public interface IAboutFeatureRepository
    {
        Task<IEnumerable<AboutFeature>> GetAllAsync();

        Task<AboutFeature> GetByIdAsync(int id);

        Task<IEnumerable<AboutFeature>> GetByAboutIdAsync(int aboutId);

        Task<AboutFeature> AddAsync(AboutFeature feature);

        Task<AboutFeature> UpdateAsync(AboutFeature feature);

        Task<bool> DeleteAsync(int id);
    }
}