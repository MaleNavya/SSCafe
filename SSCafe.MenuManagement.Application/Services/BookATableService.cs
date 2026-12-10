using SSCafe.MenuManagement.Application.DTOs;
using SSCafe.MenuManagement.Application.Interfaces;
using SSCafe.MenuManagement.Domain.Entities;

namespace SSCafe.MenuManagement.Application.Services
{
    public class BookATableService
    {
        private readonly IBookATableRepository _bookATable;

        public BookATableService(IBookATableRepository bookATable)
        {
            _bookATable = bookATable;
        }

        public void AddBooking(BookATableDto booking)
        {
            var newBooking = new BookATable
            {
                Name = booking.Name,
                Email = booking.Email,
                PhoneNumber = booking.PhoneNumber,
                Message = booking.Message
            };

            _bookATable.AddBooking(newBooking);
        }
    }
}