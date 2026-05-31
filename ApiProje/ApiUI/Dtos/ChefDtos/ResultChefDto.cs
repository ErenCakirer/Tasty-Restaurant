using Newtonsoft.Json;

namespace ApiUI.Dtos.ChefDtos
{
    public class ResultChefDto
    {
        [JsonProperty("chefID")]
        public int ChefID { get; set; }

        [JsonProperty("nameSurname")]
        public string NameSurname { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("imageUrl")]
        public string ImageUrl { get; set; }
    }
}