using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace ApiUI.Controllers
{
    public class AıController : Controller
    {
        [HttpGet]
        public IActionResult CreateRecipe()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateRecipe(string prompt)
        {
            string malzemeler = prompt.ToLower();
            string yemekAdi = "Şefin Özel Karışımı";
            string sure = "25 Dakika";
            string kisilik = "2 Kişilik";
            string ekMalzemeler = "Tuz, Karabiber, Zeytinyağı";
            string adimlar = "<li>Malzemeleri güzelce yıkayın ve doğrayın.</li><li>Tavaya zeytinyağı ekleyip malzemeleri soteleyin.</li><li>Kısık ateşte baharatlarla harmanlayarak servis edin.</li>";

         
            if (malzemeler.Contains("tavuk") && malzemeler.Contains("mantar"))
            {
                yemekAdi = "Köri Soslu Mantarlı Tavuk";
                sure = "30 Dakika";
                ekMalzemeler = "Sıvı krema, Köri, Tereyağı, Sarımsak";
                adimlar = "<li>Tavukları küp küp doğrayıp suyunu çekene kadar soteleyin.</li>" +
                          "<li>Mantarları ve sarımsakları ekleyerek yüksek ateşte sotelemeye devam edin.</li>" +
                          "<li>Kremayı ve köriyi ilave edip kısık ateşte 5 dakika tıkırdatın. Sıcak servis yapın.</li>";
            }
            else if (malzemeler.Contains("peynir") && malzemeler.Contains("domates"))
            {
                yemekAdi = "Akdeniz Usulü Fırınlanmış Peynir";
                sure = "15 Dakika";
                ekMalzemeler = "Kekik, Pul biber, Zeytin, Ekmek dilimleri";
                adimlar = "<li>Domatesleri halka halka doğrayıp fırın kabına dizin.</li>" +
                          "<li>Üzerine dilimlenmiş peynirleri ve zeytinleri yerleştirin.</li>" +
                          "<li>Zeytinyağı ve bol kekik gezdirip 180°C fırında peynirler kızarana kadar pişirin.</li>";
            }
            else if (malzemeler.Contains("makarna") || malzemeler.Contains("kıyma"))
            {
                yemekAdi = "Geleneksel Bolonez Soslu Makarna";
                sure = "20 Dakika";
                ekMalzemeler = "Salça, Soğan, Sarımsak, Fesleğen";
                adimlar = "<li>Makarnayı bol tuzlu suda dişe gelecek şekilde (al dente) haşlayın.</li>" +
                          "<li>Ayrı bir tavada soğan, sarımsak ve kıymayı salçayla kavurarak sosu hazırlayın.</li>" +
                          "<li>Makarnayı süzüp sosla birleştirin, taze fesleğenle servis edin.</li>";
            }
            else if (malzemeler.Contains("patates"))
            {
                yemekAdi = "Fırında Baharatlı Çıtır Patates Elmaları";
                sure = "35 Dakika";
                ekMalzemeler = "Toz kırmızı biber, Biberiye, Sarımsak tozu";
                adimlar = "<li>Patatesleri elma dilim şeklinde doğrayıp nişastasının gitmesi için suda bekletin.</li>" +
                          "<li>Kuruladıktan sonra zeytinyağı ve baharatlarla iyice harmanlayın.</li>" +
                          "<li>200°C fırında dışı çıtır, içi yumuşak olana kadar fırınlayın.</li>";
            }
            string yapayZekaFormatindaMetin =
                $"<h3>🤖 Yapay Zeka Önerisi: {yemekAdi}</h3>" +
                $"<p><strong>⏱️ Süre:</strong> {sure} | <strong>👥 Porsiyon:</strong> {kisilik}</p>" +
                $"<p><strong>🛒 Temel Malzemeler:</strong> {prompt}</p>" +
                $"<p><strong>🧂 Şefin Ekledikleri:</strong> {ekMalzemeler}</p>" +
                $"<hr/>" +
                $"<h4>👨‍🍳 Hazırlanışı:</h4>" +
                $"<ul>{adimlar}</ul>";
            var mockResponse = new OpenAIResponse
            {
                choices = new List<Choice>
                {
                    new Choice
                    {
                        message = new Message
                        {
                            role = "assistant",
                            content = yapayZekaFormatindaMetin
                        }
                    }
                }
            };
            ViewBag.Recipe = mockResponse.choices[0].message.content;
            await Task.Delay(300);

            return View();
        }
    }
    public class OpenAIResponse
    {
        public List<Choice> choices { get; set; }
    }

    public class Choice
    {
        public Message message { get; set; }
    }

    public class Message
    {
        public string role { get; set; }
        public string content { get; set; }
    }
}