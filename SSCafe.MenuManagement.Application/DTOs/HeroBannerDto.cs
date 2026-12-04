using System.ComponentModel.DataAnnotations;

namespace SSCafe.MenuManagement.Application.DTOs
{
    public class HeroBannerDto
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public string BgImagePath { get; set; } = string.Empty;

        [Required]
        public string ImagePath1 { get; set; } = string.Empty;

        public string ImagePath2 { get; set; } = string.Empty;

        public string ImagePath3 { get; set; } = string.Empty;
    }
}