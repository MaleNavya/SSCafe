
namespace SSCafe.UserManagement.Domain.Entities
{
    public class HomeBanner
    {
        public int Id { get; set; }

        public string Heading { get; set; } = string.Empty;

        public string? SubHeading { get; set; }

        public string? ButtonText { get; set; }

        public string? ButtonLink { get; set; }

        public string? BackgroundImage { get; set; }

        public string? CoffeeImage { get; set; }

       
    }
}
