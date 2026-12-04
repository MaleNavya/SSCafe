using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class AboutFeatureService
    {
        private readonly IAboutFeatureRepository _repository;

        public AboutFeatureService(IAboutFeatureRepository repository)
        {
            _repository = repository;
        }

        // GET ALL
        public async Task<IEnumerable<AboutFeatureDto>> GetAllAsync()
        {
            var data = await _repository.GetAllAsync();

            return data.Select(x => new AboutFeatureDto
            {
                Id = x.Id,
                AboutId = x.AboutId,
                ImagePath = x.ImagePath,
                Title = x.Title,
                Description = x.Description
            }).ToList();
        }

        // GET BY ID
        public async Task<AboutFeatureDto> GetByIdAsync(int id)
        {
            var x = await _repository.GetByIdAsync(id);

            if (x == null)
                return null;

            return new AboutFeatureDto
            {
                Id = x.Id,
                AboutId = x.AboutId,
                ImagePath = x.ImagePath,
                Title = x.Title,
                Description = x.Description
            };
        }

        // GET BY ABOUT ID
        public async Task<IEnumerable<AboutFeatureDto>> GetByAboutIdAsync(int aboutId)
        {
            var data = await _repository.GetByAboutIdAsync(aboutId);

            return data.Select(x => new AboutFeatureDto
            {
                Id = x.Id,
                AboutId = x.AboutId,
                ImagePath = x.ImagePath,
                Title = x.Title,
                Description = x.Description
            }).ToList();
        }

        // CREATE
        public async Task<AboutFeatureDto> CreateAsync(AboutFeatureDto dto)
        {
            var feature = new AboutFeature
            {
                AboutId = dto.AboutId,
                ImagePath = dto.ImagePath,
                Title = dto.Title,
                Description = dto.Description
            };

            var result = await _repository.AddAsync(feature);

            return new AboutFeatureDto
            {
                Id = result.Id,
                AboutId = result.AboutId,
                ImagePath = result.ImagePath,
                Title = result.Title,
                Description = result.Description
            };
        }

        // UPDATE
        public async Task<AboutFeatureDto> UpdateAsync(int id, AboutFeatureDto dto)
        {
            var feature = await _repository.GetByIdAsync(id);

            if (feature == null)
                return null;

            feature.AboutId = dto.AboutId;
            feature.ImagePath = dto.ImagePath;
            feature.Title = dto.Title;
            feature.Description = dto.Description;

            var result = await _repository.UpdateAsync(feature);

            return new AboutFeatureDto
            {
                Id = result.Id,
                AboutId = result.AboutId,
                ImagePath = result.ImagePath,
                Title = result.Title,
                Description = result.Description
            };
        }

        // DELETE
        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}