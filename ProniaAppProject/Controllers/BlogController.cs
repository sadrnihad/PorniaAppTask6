using Microsoft.AspNetCore.Mvc;

namespace ProniaAppFTB.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
