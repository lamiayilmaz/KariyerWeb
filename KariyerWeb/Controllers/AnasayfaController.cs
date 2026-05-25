using Microsoft.AspNetCore.Mvc;

namespace KariyerWeb.Controllers
{
    public class AnasayfaController : Controller
    {
        public IActionResult Anasayfa()
        {
            return View();
        }
    }
}
