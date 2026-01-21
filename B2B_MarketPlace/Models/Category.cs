namespace B2B_MarketPlace.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        public string CategoryName { get; set; }

        public string Description { get; set; }


        // Navigation Property
        public ICollection<Product> Products { get; set; }

    }
}
