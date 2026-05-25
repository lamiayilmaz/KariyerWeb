using Microsoft.AspNetCore.Mvc;

namespace KariyerWeb.Controllers
{
    public class MesajlarController : Controller
    {
        public IActionResult Mesajlar()
        {
            return View();
        }
    }
}
