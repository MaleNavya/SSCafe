using Microsoft.AspNetCore.Mvc;

namespace SSCafe.APIGateway.Controllers
{
    public class FormControllers : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

    }
}
