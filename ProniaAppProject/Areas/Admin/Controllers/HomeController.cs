using Microsoft.AspNetCore.Mvc;

namespace ProniaAppFTB.Areas.Admin.Controllers
{
    public class HomeController : Controller
    {

        [Area("admin")]

        public IActionResult Index()
        {
            return View();
        }
    }
}
