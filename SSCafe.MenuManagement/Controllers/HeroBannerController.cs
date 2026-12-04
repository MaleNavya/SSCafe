using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HeroBannerController : ControllerBase
    {
        private readonly HeroBannerService _heroBannerService;

        public HeroBannerController(HeroBannerService heroBannerService)
        {
            _heroBannerService = heroBannerService;
        }

        // GET ALL
        [HttpGet]
        public IActionResult GetAllHeroBanners()
        {
            var banners = _heroBannerService.GetAllHeroBanners();

            return Ok(banners);
        }

        // GET BY ID
        [HttpGet("{id:int}")]
        public IActionResult GetHeroBannerById(int id)
        {
            var banner = _heroBannerService.GetHeroBannerById(id);

            if (banner == null)
            {
                return NotFound(new
                {
                    message = "Hero Banner not found."
                });
            }

            return Ok(banner);
        }

        // ADD
        [HttpPost]
        public IActionResult AddHeroBanner([FromBody] HeroBannerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var banner = _heroBannerService.AddHeroBanner(dto);

            return CreatedAtAction(
                nameof(GetHeroBannerById),
                new { id = banner.Id },
                banner
            );
        }

        // UPDATE
        [HttpPut("{id:int}")]
        public IActionResult UpdateHeroBanner(
            int id,
            [FromBody] HeroBannerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedBanner =
                _heroBannerService.UpdateHeroBanner(id, dto);

            if (updatedBanner == null)
            {
                return NotFound(new
                {
                    message = "Hero Banner not found."
                });
            }

            return Ok(new
            {
                message = "Hero Banner updated successfully.",
                data = updatedBanner
            });
        }

        // DELETE
        [HttpDelete("{id:int}")]
        public IActionResult DeleteHeroBanner(int id)
        {
            var deleted = _heroBannerService.DeleteHeroBanner(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    message = "Hero Banner not found."
                });
            }

            return Ok(new
            {
                message = "Hero Banner deleted successfully."
            });
        }
    }
}