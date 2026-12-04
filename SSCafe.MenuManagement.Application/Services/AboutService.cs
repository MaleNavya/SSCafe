using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;
using SSCafe.MenuManagement.Domain.Interfaces;

namespace SSCafe.MenuManagement.Application.Services
{
    public class AboutService
    {
        private readonly IAboutRepository _aboutRepository;

        public AboutService(IAboutRepository aboutRepository)
        {
            _aboutRepository = aboutRepository;
        }

        public async Task<List<AboutDto>> GetAllAbout()
        {
            var abouts = await _aboutRepository.GetAllAsync();

            return abouts.Select(x => new AboutDto
            {
                Id = x.Id,
                ImagePath = x.ImagePath,
                Title = x.Title,
                Description = x.Description ?? string.Empty

            }).ToList();
        }

        public async Task<AboutDto?> GetAboutById(int id)
        {
            var about = await _aboutRepository.GetByIdAsync(id);

            if (about == null)
                return null;

            return new AboutDto
            {
                Id = about.Id,
                ImagePath = about.ImagePath,
                Title = about.Title,
                Description = about.Description ?? string.Empty
            };
        }

        public async Task<AboutDto> AddAbout(AboutDto aboutDto)
        {
            var about = new About
            {
                ImagePath = aboutDto.ImagePath,
                Title = aboutDto.Title,
                Description = aboutDto.Description
            };

            var result = await _aboutRepository.AddAsync(about);

            return new AboutDto
            {
                Id = result.Id,
                ImagePath = result.ImagePath,
                Title = result.Title,
                Description = result.Description ?? string.Empty
            };
        }

        public async Task<AboutDto?> UpdateAbout(int id, AboutDto aboutDto)
        {
            var about = await _aboutRepository.GetByIdAsync(id);

            if (about == null)
                return null;

            about.ImagePath = aboutDto.ImagePath;
            about.Title = aboutDto.Title;
            about.Description = aboutDto.Description;

            var updatedAbout = await _aboutRepository.UpdateAsync(about);

            return new AboutDto
            {
                Id = updatedAbout.Id,
                ImagePath = updatedAbout.ImagePath,
                Title = updatedAbout.Title,
                Description = updatedAbout.Description ?? string.Empty
            };
        }

        public async Task<bool> DeleteAbout(int id)
        {
            return await _aboutRepository.DeleteAsync(id);
        }
    }
}