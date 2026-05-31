using Microsoft.AspNetCore.Mvc;

namespace ApiUI.ViewComponents.AdminLayout
{
    public class HeadLayout:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
