using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace ApiUI.ViewComponents.DashboardVC
{
    public class DashboardWidegetsVC : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DashboardWidegetsVC(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();

            var response1 = await client.GetAsync("https://localhost:7029/api/Reservations/GetTotalReservationCount");
            if (response1.IsSuccessStatusCode)
            {
                var json1 = await response1.Content.ReadAsStringAsync();
                ViewBag.v1 = json1.Trim('"', ' ', '\n', '\r');
            }
            else { ViewBag.v1 = "0"; }
            var response2 = await client.GetAsync("https://localhost:7029/api/Reservations/GetTotalCustomerCount");
            if (response2.IsSuccessStatusCode)
            {
                var json2 = await response2.Content.ReadAsStringAsync();
                ViewBag.v2 = json2.Trim('"', ' ', '\n', '\r');
            }
            else { ViewBag.v2 = "0"; }
            var response3 = await client.GetAsync("https://localhost:7029/api/Reservations/GetPendingReservations");
            if (response3.IsSuccessStatusCode)
            {
                var json3 = await response3.Content.ReadAsStringAsync();
                ViewBag.v3 = json3.Trim('"', ' ', '\n', '\r');
            }
            else { ViewBag.v3 = "0"; }
            var response4 = await client.GetAsync("https://localhost:7029/api/Reservations/GetApprovedReservations");
            if (response4.IsSuccessStatusCode)
            {
                var json4 = await response4.Content.ReadAsStringAsync();
                ViewBag.v4 = json4.Trim('"', ' ', '\n', '\r');
            }
            else { ViewBag.v3 = "0"; }
            return View();
           
        }
    }
}