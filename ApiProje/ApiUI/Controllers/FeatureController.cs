
using ApiUI.Dtos.FeaturesDto;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace ApiUI.Controllers
{
    public class FeatureController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public FeatureController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> FeatureList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7029/api/Feature");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultFeatureDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public IActionResult CreateFeature()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateFeature(UpdateFeatureDto createFeatureDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createFeatureDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responsemessage = await client.PostAsync("https://localhost:7029/api/Feature", stringContent);
            if (responsemessage.IsSuccessStatusCode)
            {
                return RedirectToAction("FeatureList");
            }

            return View();
        }
        public async Task<IActionResult> DeleteFeature(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync("https://localhost:7029/api/Featur?id=" + id);
            return RedirectToAction("FeatureList");

        }
        [HttpGet]
        public async Task<IActionResult> UpdateFeature(int id)
        {
            var client = _httpClientFactory.CreateClient();
            // URL'yi ve ID'yi kontrol et
            var responseMessage = await client.GetAsync($"https://localhost:7029/api/Feature/GetFeature?id={id}");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();

                // Hata buradaydı: API liste döndüğü için önce List olarak alıyoruz
                var values = JsonConvert.DeserializeObject<List<GetByFeatureIdDto>>(jsonData);

                // Listenin içindeki ilk elemanı (yani asıl nesneyi) seçip View'a gönderiyoruz
                var result = values.FirstOrDefault();

                return View(result);
            }
            return RedirectToAction("FeatureList");
        }
        [HttpPost]
        public async Task<IActionResult> UpdateFeature(UpdateFeatureDto updateFeatureDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateFeatureDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync("https://localhost:7029/api/Feature/", stringContent);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("FeatureList");
            }

            return View(updateFeatureDto);
        }
    }
}
