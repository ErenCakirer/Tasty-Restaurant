namespace ApiUI.Dtos.TastyEventDto
{
    public class UpdateTastyEventDto
    {
        public int TastyEventID { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public bool Status { get; set; }
    }
}
