using System.ComponentModel.DataAnnotations.Schema;

namespace B2B_MarketPlace.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        //foreign key to User
        public int BuyerId { get; set; }
        // relation to User
        public UserRole Buyer { get; set; }

        public DateTime OrderDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]

        public decimal TotalAmount { get; set; }

        public OrderStatus Status { get; set; }
        

        // navigation
        public ICollection<Order_Item> Order_Items { get; set; }

        public Payment Payment { get; set; }    


    }
}
