using ApiUI.Dtos.ChefDtos;
using ApiUI.Dtos.MessageDtod;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ApiUI.ViewComponents.AdminLayout
{
    public class NavbarMessageListAdmin : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public NavbarMessageListAdmin(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var responsemessage = await client.GetAsync("https://localhost:7029/api/Messages/MessageListByIsReadFalse");
            if (responsemessage.IsSuccessStatusCode)
            {
                var jsonData = await responsemessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultMessageByFalse>>(jsonData);
                return View(values);
            }
            {
                return View();
            }
        }
    }
}
