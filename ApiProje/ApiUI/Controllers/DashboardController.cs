using Microsoft.AspNetCore.Mvc;

namespace ApiUI.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
