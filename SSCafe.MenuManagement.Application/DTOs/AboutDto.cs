using System.Collections.Generic;

namespace SSCafe.MenuManagement.Application.DTOs
{
    public class AboutDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Subtitle { get; set; } = string.Empty;

        public string Heading { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string ImagePath { get; set; } = string.Empty;

        
    }
}