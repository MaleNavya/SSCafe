
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;
using SSCafe.MenuManagement.Application.Interfaces;

namespace SSCafe.MenuManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AboutController : ControllerBase
    {
        private readonly AboutService _aboutService;
        private readonly IFileStorageService _fileStorageService;

        public AboutController(
            AboutService aboutService,
            IFileStorageService fileStorageService)
        {
            _aboutService = aboutService;
            _fileStorageService = fileStorageService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAbout()
        {
            var abouts = await _aboutService.GetAllAbout();
            return Ok(abouts);
        }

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
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> AddAbout([FromForm] AboutDto aboutDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (aboutDto.Image != null && aboutDto.Image.Length > 0)
            {
                aboutDto.ImagePath =
                    await _fileStorageService.UploadFileAsync(
                        aboutDto.Image,
                        "about"
                    );
            }

            var result = await _aboutService.AddAbout(aboutDto);

            return CreatedAtAction(
                nameof(GetAboutById),
                new { id = result.Id },
                result
            );
        }

        // PUT: api/About/5
        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateAbout(
            int id,
            [FromForm] AboutDto aboutDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingAbout = await _aboutService.GetAboutById(id);

            if (existingAbout == null)
                return NotFound(new { message = "About not found" });

            aboutDto.ImagePath = existingAbout.ImagePath;

            if (aboutDto.Image != null && aboutDto.Image.Length > 0)
            {
                aboutDto.ImagePath =
                    await _fileStorageService.UploadFileAsync(
                        aboutDto.Image,
                        "about"
                    );
            }

            var result = await _aboutService.UpdateAbout(id, aboutDto);

            if (result == null)
                return NotFound(new { message = "About not found" });

            if (aboutDto.Image != null &&
                aboutDto.Image.Length > 0 &&
                !string.IsNullOrWhiteSpace(existingAbout.ImagePath))
            {
                await _fileStorageService.DeleteFileAsync(
                    existingAbout.ImagePath
                );
            }

            return Ok(result);
        }

        // DELETE: api/About/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAbout(int id)
        {
            var existingAbout = await _aboutService.GetAboutById(id);

            if (existingAbout == null)
                return NotFound(new { message = "About not found" });

            var result = await _aboutService.DeleteAbout(id);

            if (!result)
                return NotFound(new { message = "About not found" });

            if (!string.IsNullOrWhiteSpace(existingAbout.ImagePath))
            {
                await _fileStorageService.DeleteFileAsync(
                    existingAbout.ImagePath
                );
            }

            return Ok(new
            {
                message = "About deleted successfully"
            });
        }
    }
}
