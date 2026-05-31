using Microsoft.AspNetCore.Mvc;

namespace ApiUI.ViewComponents.AdminLayout
{
    public class NavbarLayout:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
