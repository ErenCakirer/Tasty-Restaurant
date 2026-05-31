using Microsoft.AspNetCore.Mvc;

namespace ApiUI.ViewComponents.HomePageVC
{
    public class HomePageCP : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public HomePageCP(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task< IViewComponentResult >InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();

            var client1 = await client.GetAsync("https://localhost:7029/api/Statistics/ProductCount");
            if (client1.IsSuccessStatusCode)
            {
                var json1 = await client1.Content.ReadAsStringAsync();
                ViewBag.v1 = json1.Trim('"', ' ', '\n', '\r');
            }
            else { ViewBag.v1 = "0"; }


            var client2 = await client.GetAsync("https://localhost:7029/api/Statistics/ReservationsCount");
            if (client2.IsSuccessStatusCode)
            {
                var json2 = await client2.Content.ReadAsStringAsync();
                ViewBag.v2 = json2.Trim('"', ' ', '\n', '\r');
            }
            else { ViewBag.v2 = "0"; }


            var client3 = await client.GetAsync("https://localhost:7029/api/Statistics/ChefCount");
            if (client3.IsSuccessStatusCode)
            {
                var json3 = await client3.Content.ReadAsStringAsync();
                ViewBag.v3 = json3.Trim('"', ' ', '\n', '\r');
            }
            else { ViewBag.v3 = "0"; }


            var client4 = await client.GetAsync("https://localhost:7029/api/Statistics/GuessCount");
            if (client4.IsSuccessStatusCode)
            {
                var json4 = await client4.Content.ReadAsStringAsync();
                ViewBag.v4 = json4.Trim('"', ' ', '\n', '\r');
            }
            else { ViewBag.v4 = "0"; }

            return View();
        }
    }
}
