using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace B2B_MarketPlace.Models
{
    public class Order_Item
    {
        [Key]
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }


        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int quantity { get; set; }

        public decimal Price { get; set; }

        // Optional: store SellerId to avoid joining with Product
        public int SellerId { get; set; }

        public User Seller { get; set; }



    }
}
