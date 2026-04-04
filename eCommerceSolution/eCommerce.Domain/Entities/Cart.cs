namespace eCommerce.Domain.Entities
{
    public class Cart : BaseEntity
    {
        public int UserId { get; set; }

        // Navigation properties
        public virtual User User { get; set; }
        public virtual ICollection<CartItem> CartItems { get; set; }

        public decimal TotalAmount => CartItems?.Sum(item => item.TotalPrice) ?? 0;
    }
}