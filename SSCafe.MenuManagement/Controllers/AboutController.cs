using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutController : ControllerBase
    {
        private readonly AboutService _aboutService;

        public AboutController(AboutService aboutService)
        {
            _aboutService = aboutService;
        }

        // GET: api/About
        [HttpGet]
        public async Task<IActionResult> GetAllAbout()
        {
            var abouts = await _aboutService.GetAllAbout();

            return Ok(abouts);
        }

        // GET: api/About/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAboutById(int id)
        {
            var about = await _aboutService.GetAboutById(id);

            if (about == null)
                return NotFound(new { message = "About not found" });

            return Ok(about);
        }

        // POST: api/About
        [HttpPost]
        public async Task<IActionResult> AddAbout([FromBody] AboutDto aboutDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _aboutService.AddAbout(aboutDto);

            return CreatedAtAction(
                nameof(GetAboutById),
                new { id = result.Id },
                result
            );
        }

        // PUT: api/About/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAbout(
            int id,
            [FromBody] AboutDto aboutDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _aboutService.UpdateAbout(id, aboutDto);

            if (result == null)
                return NotFound(new { message = "About not found" });

            return Ok(result);
        }

        // DELETE: api/About/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAbout(int id)
        {
            var result = await _aboutService.DeleteAbout(id);

            if (!result)
                return NotFound(new { message = "About not found" });

            return Ok(new { message = "About deleted successfully" });
        }
    }
}