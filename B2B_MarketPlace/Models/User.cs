using Microsoft.AspNetCore.Identity;

namespace B2B_MarketPlace.Models
{
    public class User
    {
        public int userId { get; set; }
        public string UserName { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public UserRole Role { get; set; }

        public ICollection<Order_Item> Order_Items { get; set; }


        // Navigation 
        public ICollection<Product> Products { get; set; }

        public ICollection<Order> Orders { get; set; }


    }
}
