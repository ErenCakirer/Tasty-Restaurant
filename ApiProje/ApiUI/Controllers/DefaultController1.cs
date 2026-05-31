using Microsoft.AspNetCore.Mvc;

namespace ApiUI.Controllers
{
    public class DefaultController1 : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
       
    }
}
