namespace SSCafe.MenuManagement.Domain.Entities
{
    public class HeroBanner
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string BgImagePath { get; set; } = string.Empty;

        public string ImagePath1 { get; set; } = string.Empty;

        public string ImagePath2 { get; set; } = string.Empty;

        public string ImagePath3 { get; set; } = string.Empty;
    }
}