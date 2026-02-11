using Microsoft.AspNetCore.Identity;

namespace OnlineShoppingApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public virtual ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
