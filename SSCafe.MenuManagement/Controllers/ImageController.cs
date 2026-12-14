
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.Interfaces;

namespace SSCafe.MenuManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImageController : ControllerBase
    {
        private readonly IS3Service _s3Service;

        public ImageController(IS3Service s3Service)
        {
            _s3Service = s3Service;
        }

        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> UploadImage(
            IFormFile file,
            CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Please select an image.");

            if (file.Length > 5 * 1024 * 1024)
                return BadRequest("Image must be under 5 MB.");

            try
            {
                await using var stream = file.OpenReadStream();

                var imageKey = await _s3Service.UploadImageAsync(
                    stream,
                    file.FileName,
                    file.ContentType,
                    cancellationToken);

                return Ok(new
                {
                    message = "Image uploaded successfully",
                    imageKey
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Image upload failed."
                });
            }
        }
    }
}
