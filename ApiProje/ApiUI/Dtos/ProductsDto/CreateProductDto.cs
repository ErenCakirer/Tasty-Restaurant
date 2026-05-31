namespace ApiUI.Dtos.ProductsDto
{
    public class CreateProductDto
    {
     
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public int Price { get; set; }
        public string ImageUrl { get; set; }
        public int CategoryID { get; set; }
    }
}
