using Microsoft.AspNetCore.Mvc;

namespace ApiUI.ViewComponents
{
    public class HeadVC:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
