namespace B2B_MarketPlace.Models
{
  
        public enum UserRole
        {
            Admin = 1,
            Seller = 2,
            Buyer = 3

        }

        public enum  OrderStatus
        {
            Pending = 1,
            Processing = 2,
            Shipped = 3,
            Delivered = 4,
            Cancelled = 5

        }

        public enum  PaymentMethod 
        {
            Bank = 1,
            Online = 2
        }

}
