using Microsoft.AspNetCore.Mvc;

namespace ApiUI.ViewComponents.AdminLayout
{
    public class SidebarAdminLayout:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
