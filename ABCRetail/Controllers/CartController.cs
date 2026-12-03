using ABCRetail.Models;
using ABCRetail.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetail.Controllers
{
    public class CartController : Controller
    {
        private readonly AzureTableService _tableService;
        private const string CART_KEY = "Cart";
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(AzureTableService tableService, UserManager<ApplicationUser> userManager)
        {
            _tableService = tableService;
            _userManager = userManager;
        }

        // Helper to get unique cart key per user
        private async Task<string> GetUserCartKey()
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                return $"{CART_KEY}_{user.Id}";
            }
            return CART_KEY; // fallback for anonymous users
        }

        // GET: /Cart
        public async Task<IActionResult> Index()
        {
            var cartKey = await GetUserCartKey();
            var items = HttpContext.Session.GetObject<List<CartItem>>(cartKey) ?? new List<CartItem>();

            ViewBag.Total = items.Sum(i => i.Price * i.Quantity);

            return View(items);
        }

        // POST: /Cart/Add/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(string ProductId, int quantity = 1)
        {
            if (string.IsNullOrEmpty(ProductId) || quantity <= 0)
                return BadRequest("Invalid product or quantity.");

            var product = await _tableService.GetProductAsync(ProductId);
            if (product == null)
                return NotFound("Product not found.");

            var cartKey = await GetUserCartKey();
            var cart = HttpContext.Session.GetObject<List<CartItem>>(cartKey) ?? new List<CartItem>();

            var existingItem = cart.FirstOrDefault(c => c.ProductId == product.RowKey);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = product.RowKey,
                    Title = product.Name,
                    Price = (decimal)product.Price,
                    Quantity = quantity
                });
            }

            HttpContext.Session.SetObject(cartKey, cart);

            return RedirectToAction("Index");
        }

        // POST: /Cart/Remove/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(string id)
        {
            var cartKey = await GetUserCartKey();
            var cart = HttpContext.Session.GetObject<List<CartItem>>(cartKey) ?? new List<CartItem>();

            var item = cart.FirstOrDefault(c => c.ProductId == id);
            if (item != null)
            {
                cart.Remove(item);
                HttpContext.Session.SetObject(cartKey, cart);
            }

            return RedirectToAction("Index");
        }

        // POST: /Cart/Clear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Clear()
        {
            var cartKey = await GetUserCartKey();
            HttpContext.Session.SetObject(cartKey, new List<CartItem>());
            return RedirectToAction("Index");
        }

        // POST: /Cart/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(string deliveryAddress)
        {
            if (!User.Identity.IsAuthenticated)
                return Redirect("/Identity/Account/Login");

            var cartKey = await GetUserCartKey();
            var items = HttpContext.Session.GetObject<List<CartItem>>(cartKey) ?? new List<CartItem>();

            var user = await _userManager.GetUserAsync(User);
            var buyerName = user.FullName;
            var buyerEmail = user.Email;

            if (!items.Any())
                return RedirectToAction("Index");

            var orderId = Guid.NewGuid().ToString();
            var order = new Order
            {
                RowKey = orderId,
                PartitionKey = "order",
                BuyerEmail = buyerEmail,
                BuyerName = buyerName,
                CreatedAt = DateTime.UtcNow,
                DeliveryAddress = deliveryAddress,
                Total = (double)items.Sum(i => i.Price * i.Quantity)
            };

            await _tableService.AddOrderAsync(order);

            foreach (var it in items)
            {
                var orderItem = new OrderItem
                {
                    RowKey = Guid.NewGuid().ToString(),
                    PartitionKey = orderId,
                    ProductId = it.ProductId,
                    Quantity = it.Quantity,
                    UnitPrice = (double)it.Price
                };

                await _tableService.AddOrderItemAsync(orderItem);
            }

            HttpContext.Session.SetObject(cartKey, new List<CartItem>());

            return RedirectToAction("ThankYou", "Cart", new { orderId });
        }

        // GET: /Cart/ThankYou
        public IActionResult ThankYou(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return RedirectToAction("Index");

            ViewData["OrderId"] = orderId;
            return View();
        }
    }
}
