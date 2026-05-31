using Microsoft.AspNetCore.Mvc;

namespace ApiUI.ViewComponents
{
    public class NavbarVC:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
