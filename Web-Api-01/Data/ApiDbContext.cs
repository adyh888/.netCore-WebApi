using Microsoft.EntityFrameworkCore;
using Web_Api_01.Models;

namespace Web_Api_01.Data
{
    public class ApiDbContext:DbContext
    {
        public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options) 
        {
            
        }

        public DbSet<Product> Products { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderDetails> OrderDetails { get; set; }

        public DbSet<User> Users { get; set; }

        public DbSet<ShoppingCartItem> ShoppingCartItems { get; set; }




    }
}
