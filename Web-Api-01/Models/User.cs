namespace Web_Api_01.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public int Phone { get; set; }

        public string PasswordHash { get; set; }

        public string Role { get; set; } = "User";

        public ICollection<ShoppingCartItem> ShoppingCartItems { get; set; }

        public ICollection<Order> Orders { get; set; }
    }
}
