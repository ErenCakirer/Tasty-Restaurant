using ApiUI.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;

namespace ApiUI.ViewComponents.DashboardVC
{
    public class DashboardMainChartVC : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DashboardMainChartVC(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7029/api/Reservations/GetRevenueChartData");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var vm = JsonConvert.DeserializeObject<RevenueChartViewModel>(jsonData);
                vm.WeeklyEarnings = (vm.TotalCustomers * 850) / 4;
                vm.MonthlyEarnings = vm.TotalCustomers * 920;
                vm.YearlyEarnings = vm.TotalCustomers * 12500;

                return View(vm);
            }
            return View(new RevenueChartViewModel());
        }
    }
}