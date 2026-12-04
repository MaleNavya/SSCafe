namespace SSCafe.MenuManagement.Application.DTOs
{
    public class ReviewDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? UserImagePath { get; set; }
        public string Comment { get; set; } = string.Empty;
        public int Rating { get; set; }
    }
}