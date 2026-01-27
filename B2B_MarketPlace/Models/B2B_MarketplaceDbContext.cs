using Microsoft.EntityFrameworkCore;
using B2B_MarketPlace.Models;

namespace B2B_MarketPlace.Models
{
    public class B2B_MarketplaceDbContext : DbContext
    {
        public B2B_MarketplaceDbContext(DbContextOptions<B2B_MarketplaceDbContext> options) : base(options)
        {
        }
        //Dbset 
        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
            
        public DbSet<Order> Orders { get; set; }
            
        public DbSet<Order_Item> Order_Items { get; set; }
        public DbSet<Payment> Payments { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Payment)
                .WithOne(p => p.Order)
                .HasForeignKey<Payment>(p => p.OrderId);


            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>();

            modelBuilder.Entity<Order_Item>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.Order_Items)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Order_Item>()
                .HasOne(oi => oi.Product)
                .WithMany(p => p.Order_Items)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order_Item>()
                .HasOne(oi => oi.Seller)
                .WithMany(u => u.Order_Items)
                .HasForeignKey(oi => oi.SellerId)
                .OnDelete(DeleteBehavior.Restrict);





            /*
            // Enum conversions (optional: store as string for readability)
            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>();

            modelBuilder.Entity<Order>()
                .Property(p => p.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Payment>()
                .Property(p => p.Method)
                .HasConversion<string>();

            // user -> Product (1-M)

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Seller)
                .WithMany(p => p.Products)
                .HasForeignKey(p => p.SellerId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Order>()
                .HasOne(p => p.Buyer)
                .WithMany(p => p.Orders)
                .HasForeignKey(p => p.BuyerId)
                .OnDelete(DeleteBehavior.Restrict);



        
        */
        }


    }
}
