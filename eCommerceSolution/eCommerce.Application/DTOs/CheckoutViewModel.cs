using eCommerce.Domain.Enums;

namespace eCommerce.Application.DTOs
{
    public class CheckoutViewModel
    {
        public decimal CartTotal { get; set; }
        public List<AddressDto> Addresses { get; set; }
        public int SelectedAddressId { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
    }
}