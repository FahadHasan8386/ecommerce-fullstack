using Microsoft.AspNetCore.Mvc;
using eCommerce.Application.Services;
using eCommerce.Application.DTOs;
using System.Threading.Tasks;

namespace eCommerce.Web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index(int? categoryId, string sort = "name")
        {
            var products = await _productService.GetAllProductsAsync();

            if (categoryId.HasValue)
            {
                products = await _productService.GetProductsByCategoryAsync(categoryId.Value);
                ViewBag.CurrentCategoryId = categoryId;
            }

            // Sort products
            products = sort switch
            {
                "price-asc" => products.OrderBy(p => p.Price),
                "price-desc" => products.OrderByDescending(p => p.Price),
                _ => products.OrderBy(p => p.Name)
            };

            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}