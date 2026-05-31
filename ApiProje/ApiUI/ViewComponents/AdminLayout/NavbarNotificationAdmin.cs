using ApiUI.Dtos.MessageDtod;
using ApiUI.Dtos.NotificationDto;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ApiUI.ViewComponents.AdminLayout
{
    public class NavbarNotificationAdmin : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public NavbarNotificationAdmin(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var responsemessage = await client.GetAsync("https://localhost:7029/api/Notification");
            if (responsemessage.IsSuccessStatusCode)
            {
                var jsonData = await responsemessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultNotificationDto>>(jsonData);
                return View(values);
            }
            {
                return View();
            }
        }
    }
}
