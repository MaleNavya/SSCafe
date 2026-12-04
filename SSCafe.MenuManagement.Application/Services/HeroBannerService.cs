using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class HeroBannerService
    {
        private readonly IHeroBanner _heroBanner;

        public HeroBannerService(IHeroBanner heroBanner)
        {
            _heroBanner = heroBanner;
        }

        // GET ALL
        public IEnumerable<HeroBannerDto> GetAllHeroBanners()
        {
            return _heroBanner.GetAllHeroBanners()
                .Select(heroBanner => new HeroBannerDto
                {
                    Id = heroBanner.Id,
                    Title = heroBanner.Title,
                    Description = heroBanner.Description,
                    BgImagePath = heroBanner.BgImagePath,
                    ImagePath1 = heroBanner.ImagePath1,
                    ImagePath2 = heroBanner.ImagePath2,
                    ImagePath3 = heroBanner.ImagePath3
                })
                .ToList();
        }

        // GET BY ID
        public HeroBannerDto? GetHeroBannerById(int id)
        {
            var heroBanner = _heroBanner.GetHeroBannerById(id);

            if (heroBanner == null)
                return null;

            return MapToDto(heroBanner);
        }

        // ADD
        public HeroBannerDto AddHeroBanner(HeroBannerDto dto)
        {
            var heroBanner = new HeroBanner
            {
                Title = dto.Title,
                Description = dto.Description,
                BgImagePath = dto.BgImagePath,
                ImagePath1 = dto.ImagePath1,
                ImagePath2 = dto.ImagePath2,
                ImagePath3 = dto.ImagePath3
            };

            _heroBanner.AddHeroBanner(heroBanner);

            return MapToDto(heroBanner);
        }

        // UPDATE
        public HeroBannerDto? UpdateHeroBanner(int id, HeroBannerDto dto)
        {
            var heroBanner = _heroBanner.GetHeroBannerById(id);

            if (heroBanner == null)
                return null;

            heroBanner.Title = dto.Title;
            heroBanner.Description = dto.Description;
            heroBanner.BgImagePath = dto.BgImagePath;
            heroBanner.ImagePath1 = dto.ImagePath1;
            heroBanner.ImagePath2 = dto.ImagePath2;
            heroBanner.ImagePath3 = dto.ImagePath3;

            _heroBanner.UpdateHeroBanner(heroBanner);

            return MapToDto(heroBanner);
        }

        // DELETE
        public bool DeleteHeroBanner(int id)
        {
            var heroBanner = _heroBanner.GetHeroBannerById(id);

            if (heroBanner == null)
                return false;

            _heroBanner.DeleteHeroBanner(id);

            return true;
        }

        // MAPPING
        private static HeroBannerDto MapToDto(HeroBanner heroBanner)
        {
            return new HeroBannerDto
            {
                Id = heroBanner.Id,
                Title = heroBanner.Title,
                Description = heroBanner.Description,
                BgImagePath = heroBanner.BgImagePath,
                ImagePath1 = heroBanner.ImagePath1,
                ImagePath2 = heroBanner.ImagePath2,
                ImagePath3 = heroBanner.ImagePath3
            };
        }
    }
}