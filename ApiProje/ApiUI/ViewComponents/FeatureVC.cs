using ApiUI.Dtos.FeaturesDto;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ApiUI.ViewComponents
{
    public class FeatureVC:ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public FeatureVC(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient();
            var responsemessage = await client.GetAsync("https://localhost:7029/api/Features");
            if (responsemessage.IsSuccessStatusCode)
            {
                var jsonData = await responsemessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultFeatureDto>>(jsonData);
                return View(values);
            }
            return View();
        }
    }
}
