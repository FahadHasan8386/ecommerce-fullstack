using eCommerce.Domain.Enums;
using System.Net;

namespace eCommerce.Domain.Entities
{
    public class Order : BaseEntity
    {
        public string OrderNumber { get; set; }
        public int UserId { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public decimal Subtotal { get; set; }
        public decimal Tax { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal TotalAmount { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        // Foreign keys
        public int? PaymentId { get; set; }
        public int ShippingAddressId { get; set; }

        // Navigation properties
        public virtual User User { get; set; }
        public virtual Payment Payment { get; set; }
        public virtual Address ShippingAddress { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }
}