
using Microsoft.AspNetCore.Mvc;
using SSCafe.UserManagement.Domain.Entities;
using SSCafe.UserManagement.Domain.Interfaces;

namespace SSCafe.UserManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeBannerController : ControllerBase
    {
        private readonly IHomeBannerRepository _homeBannerRepository;

        public HomeBannerController(IHomeBannerRepository homeBannerRepository)
        {
            _homeBannerRepository = homeBannerRepository;
        }

        // GET: api/HomeBanner
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var banners = await _homeBannerRepository.GetAllAsync();
            return Ok(banners);
        }

        // GET: api/HomeBanner/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var banner = await _homeBannerRepository.GetByIdAsync(id);

            if (banner == null)
                return NotFound("Home banner not found.");

            return Ok(banner);
        }

        // POST: api/HomeBanner
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] HomeBanner banner)
        {
            var result = await _homeBannerRepository.CreateAsync(banner);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result
            );
        }

        // PUT: api/HomeBanner/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] HomeBanner banner)
        {
            var result = await _homeBannerRepository.UpdateAsync(id, banner);

            if (result == null)
                return NotFound("Home banner not found.");

            return Ok(result);
        }

        // DELETE: api/HomeBanner/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _homeBannerRepository.DeleteAsync(id);

            if (!result)
                return NotFound("Home banner not found.");

            return Ok("Home banner deleted successfully.");
        }
    }
}
