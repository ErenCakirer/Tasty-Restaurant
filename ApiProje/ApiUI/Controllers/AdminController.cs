using Microsoft.AspNetCore.Mvc;

namespace ApiWeb.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
