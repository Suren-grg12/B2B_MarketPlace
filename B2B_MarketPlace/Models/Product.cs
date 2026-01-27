using System.ComponentModel.DataAnnotations.Schema;

namespace B2B_MarketPlace.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public int SellerId { get; set; }
        // nevaigation property
        public User Seller { get; set; }

        public int CategoryId { get; set; }
        // navigation property
        public Category Category { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int QuantityAvilable { get; set; }

        public ICollection<Order_Item> Order_Items { get; set; }

    }
}
