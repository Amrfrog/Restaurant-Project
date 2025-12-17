using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyRestaurrant.ViewModels;
using Newtonsoft.Json;
using RestaurrantProject.Context;
using RestaurrantProject.Enums;
using RestaurrantProject.Models;
using RestaurrantProject.ViewModels;

namespace MyRestaurrant.Controllers
{

    public class CartController : Controller
    {
        private readonly MyContext _context;
        private const string CartSessionKey = "Cart";
    private readonly UserManager<ApplicationUser> _user; 

        public CartController(MyContext context, UserManager<ApplicationUser> user)
        {
            _context = context;
            _user = user;
        }

        // Helper to get current cart from session
        private List<CartitemVM> GetCart()
        {
            var sessionData = HttpContext.Session.GetString(CartSessionKey);
            return sessionData != null
                ? JsonConvert.DeserializeObject<List<CartitemVM>>(sessionData)!
                : new List<CartitemVM>();
        }

        public IActionResult OrderConfirmation()
        {
            return View();
        }   

        private void SaveCart(List<CartitemVM> cart)
        {
            HttpContext.Session.SetString(CartSessionKey, JsonConvert.SerializeObject(cart));
        }

        // 🧃 Add to cart
        public IActionResult AddToCart(int itemId)
        {
            var item = _context.Items.Find(itemId);
            if (item == null) return NotFound();

            var cart = GetCart();
            var existingItem = cart.FirstOrDefault(c => c.ItemId == itemId);

            if (existingItem != null)
                existingItem.Quantity++;
            else
                cart.Add(new CartitemVM
                {
                    ItemId = item.Id,
                    Name = item.Name,
                    Price = item.Price,
                    Quantity = 1,
                    ImagePath = item.ImagePath
                });

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        // 🧾 Show cart
        public IActionResult Index()
        {
            var cart = GetCart();
            ViewBag.Total = cart.Sum(c => c.Price * c.Quantity);
            return View(cart);
        }

        // ❌ Remove item
        public IActionResult Remove(int id)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ItemId == id);
            if (item != null) cart.Remove(item);
            SaveCart(cart);
            return RedirectToAction("Index");
        }

        // 🔄 Update quantity
        [HttpPost]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.ItemId == id);
            if (item != null && quantity > 0)
                item.Quantity = quantity;
            SaveCart(cart);
            return RedirectToAction("Index");
        }

        // ✅ Checkout (convert session cart → Order)
        [HttpPost]
        public async Task<IActionResult> Checkout(string orderType, string? address)
        {
            var cart = HttpContext.Session.GetObject<List<CartitemVM>>("Cart");
            if (cart == null || !cart.Any())
            {
                TempData["Error"] = "Your cart is empty!";
                return RedirectToAction("Index");
            }

            // Get logged-in user
            var user = await _user.GetUserAsync(User);
            if (user == null)
            {
                TempData["Error"] = "Please log in before checking out.";
                return RedirectToAction("Login", "Account");
            }

            // Validate order type
            if (!Enum.TryParse(orderType, out OrderType parsedOrderType))
            {
                TempData["Error"] = "Invalid order type selected.";
                return RedirectToAction("Index");
            }

            // Validate delivery address
            if (parsedOrderType == OrderType.Delivery && string.IsNullOrWhiteSpace(address))
            {
                TempData["Error"] = "Please enter a delivery address for delivery orders.";
                return RedirectToAction("Index");
            }

            // Create the order
            var newOrder = new Order
            {
                UserID = user.Id, // ✅ FIX: Assign the logged-in user
                CustomerName = user.UserName ?? "Unknown",
                OrderType = parsedOrderType,
                DeliveryAddress = parsedOrderType == OrderType.Delivery ? address : null,
                OrderStatus = OrderStatus.Pending,
                SubTotal = cart.Sum(i => i.Price * i.Quantity),
                CreatedAt = DateTime.Now
            };

            newOrder.Tax = newOrder.SubTotal * 0.085m;
            newOrder.Total = newOrder.SubTotal + newOrder.Tax;

            _context.Orders.Add(newOrder);
            await _context.SaveChangesAsync();

            foreach (var item in cart)
            {
                var orderItem = new OrderItem
                {
                    OrderID = newOrder.Id,
                    ItemID = item.ItemId,
                    Quanitity = item.Quantity,
                    UnitPrice = item.Price,
                    SubTotal = item.Price * item.Quantity
                };
                _context.OrderItems.Add(orderItem);
            }

            await _context.SaveChangesAsync();

            // Clear session cart
            HttpContext.Session.Remove("Cart");

            TempData["Success"] = "Order created successfully!";
            return RedirectToAction("MyOrders", "Order");
        }


    }
}

