using Microsoft.AspNetCore.Mvc;

namespace ApiUI.ViewComponents.MenuVC
{
    public class DefaultMenuWithCategories:ViewComponent
    {
       public  IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
