
using Microsoft.AspNetCore.Mvc;
using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Services;

namespace SSCafe.MenuManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookATableController : ControllerBase
    {
        private readonly BookATableService _bookATableService;

        public BookATableController(BookATableService bookATableService)
        {
            _bookATableService = bookATableService;
        }

        [HttpPost]
        public IActionResult AddBooking([FromBody] BookATableDto booking)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _bookATableService.AddBooking(booking);

            return Ok(new
            {
                message = "Table booked successfully!"
            });
        }
    }
}
