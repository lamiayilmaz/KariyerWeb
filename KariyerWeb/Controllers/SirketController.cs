using Microsoft.AspNetCore.Mvc;

namespace KariyerWeb.Controllers
{
    public class SirketController : Controller
    {
        public IActionResult GelenBasvurular()
        {
            return View();
        }

        public IActionResult Ilanlar()
        {
            return View();
        }
    }
}
