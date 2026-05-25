using Microsoft.AspNetCore.Mvc;

namespace KariyerWeb.Controllers
{
    public class HesapController : Controller
    {
        public IActionResult Giris()
        {
            return View();
        }
        public IActionResult Kayit()
        {
            return View();
        }
    }
}
