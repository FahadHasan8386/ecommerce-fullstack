using eCommerce.Application.DTOs;
using eCommerce.Application.Services;
using eCommerce.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace eCommerce.Web.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;
        private readonly UserManager<User> _userManager;

        public CheckoutController(
            ICartService cartService,
            IOrderService orderService,
            UserManager<User> userManager)
        {
            _cartService = cartService;
            _orderService = orderService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var cart = await _cartService.GetCartByUserIdAsync(user.Id);

            var model = new CheckoutViewModel
            {
                CartTotal = cart.TotalAmount,
                Addresses = user.Addresses?.ToList() ?? new List<AddressDto>(),
                PaymentMethod = Domain.Enums.PaymentMethod.CreditCard
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(CreateOrderDto model)
        {
            var user = await _userManager.GetUserAsync(User);
            var order = await _orderService.CreateOrderAsync(user.Id, model);

            TempData["Success"] = "Order placed successfully!";
            return RedirectToAction("Details", "Orders", new { id = order.Id });
        }
    }
}