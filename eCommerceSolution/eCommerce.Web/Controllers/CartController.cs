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
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly UserManager<User> _userManager;

        public CartController(ICartService cartService, UserManager<User> userManager)
        {
            _cartService = cartService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var cart = await _cartService.GetCartByUserIdAsync(user.Id);
            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var user = await _userManager.GetUserAsync(User);
            var dto = new AddToCartDto { ProductId = productId, Quantity = quantity };
            await _cartService.AddToCartAsync(user.Id, dto);

            return Json(new { success = true, message = "Product added to cart" });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
        {
            await _cartService.UpdateCartItemQuantityAsync(cartItemId, quantity);
            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveItem(int cartItemId)
        {
            await _cartService.RemoveFromCartAsync(cartItemId);
            return Json(new { success = true });
        }

        [HttpGet]
        public async Task<IActionResult> GetCartCount()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                var cart = await _cartService.GetCartByUserIdAsync(user.Id);
                var count = cart?.Items?.Sum(i => i.Quantity) ?? 0;
                return Json(new { count });
            }
            return Json(new { count = 0 });
        }
    }
}