using Microsoft.AspNetCore.Identity;

namespace eCommerce.Domain.Entities
{
    public class Role : IdentityRole<int>
    {
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}