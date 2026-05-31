using Microsoft.AspNetCore.Mvc;

namespace ApiUI.ViewComponents.DashboardVC
{
    public class DashboardEmployeeTaskVC:ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DashboardEmployeeTaskVC(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View();
        }
    }
}
