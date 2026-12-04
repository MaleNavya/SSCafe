using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.API.Controllers
{
    [Route("gateway/menu/[controller]")]
    [ApiController]
    public class AboutFeatureController : ControllerBase
    {
        private readonly AboutFeatureService _service;

        public AboutFeatureController(AboutFeatureService service)
        {
            _service = service;
        }

        // GET: gateway/menu/AboutFeature
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var features = await _service.GetAllAsync();

            return Ok(features);
        }

        // GET: gateway/menu/AboutFeature/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var feature = await _service.GetByIdAsync(id);

            if (feature == null)
                return NotFound(new
                {
                    message = "About feature not found."
                });

            return Ok(feature);
        }

      

        // POST: gateway/menu/AboutFeature
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AboutFeatureDto dto)
        {
            if (dto == null)
                return BadRequest(new
                {
                    message = "Invalid feature data."
                });

            var result = await _service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.Id },
                result
            );
        }

        // PUT: gateway/menu/AboutFeature/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] AboutFeatureDto dto)
        {
            if (dto == null)
                return BadRequest(new
                {
                    message = "Invalid feature data."
                });

            var result = await _service.UpdateAsync(id, dto);

            if (result == null)
                return NotFound(new
                {
                    message = "About feature not found."
                });

            return Ok(result);
        }

        // DELETE: gateway/menu/AboutFeature/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);

            if (!result)
                return NotFound(new
                {
                    message = "About feature not found."
                });

            return NoContent();
        }
    }
}