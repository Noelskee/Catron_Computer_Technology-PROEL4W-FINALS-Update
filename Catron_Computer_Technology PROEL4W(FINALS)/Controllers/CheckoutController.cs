using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Catron_Computer_Technology_PROEL4W_FINALS_.Data;
using Catron_Computer_Technology_PROEL4W_FINALS_.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace Catron_Computer_Technology_PROEL4W_FINALS_.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CheckoutController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Checkout/Index
        public IActionResult Index()
        {
            return View();
        }

        // GET: Checkout/checkout (lowercase)
        public IActionResult checkout()
        {
            // Check if user is logged in
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        // GET: Checkout/Payment
        // Multiple routes so both /payment and /Checkout/Payment work
        [Route("payment")]
        [Route("Checkout/Payment")]
        public IActionResult Payment()
        {
            // Check if user is logged in
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Return view with empty model (same as OnGet in Razor Page)
            return View(new PaymentPageViewModel());
        }

        // POST: Checkout/ProcessPayment
        // This matches OnPostAsync() in the Razor Page
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessPayment(OrderInputModel OrderInput)
        {
            // Check if user is logged in
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Validate model state (same as Razor Page)
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required fields";
                var viewModel = new PaymentPageViewModel
                {
                    OrderInput = OrderInput
                };
                return View("Payment", viewModel);
            }

            // Validate payment method specific fields (EXACT same as Razor Page)
            if (OrderInput.PaymentMethod == "Credit Card" || OrderInput.PaymentMethod == "Debit Card")
            {
                if (string.IsNullOrWhiteSpace(OrderInput.CardNumber) ||
                    string.IsNullOrWhiteSpace(OrderInput.ExpiryDate) ||
                    string.IsNullOrWhiteSpace(OrderInput.CVV))
                {
                    TempData["ErrorMessage"] = "Please fill in all card details";
                    var viewModel = new PaymentPageViewModel
                    {
                        OrderInput = OrderInput
                    };
                    return View("Payment", viewModel);
                }

                // Validate card number (basic validation - 16 digits)
                if (OrderInput.CardNumber.Replace(" ", "").Length != 16)
                {
                    TempData["ErrorMessage"] = "Invalid card number. Must be 16 digits.";
                    var viewModel = new PaymentPageViewModel
                    {
                        OrderInput = OrderInput
                    };
                    return View("Payment", viewModel);
                }

                // Validate CVV (3 digits)
                if (OrderInput.CVV.Length != 3)
                {
                    TempData["ErrorMessage"] = "Invalid CVV. Must be 3 digits.";
                    var viewModel = new PaymentPageViewModel
                    {
                        OrderInput = OrderInput
                    };
                    return View("Payment", viewModel);
                }
            }
            else if (OrderInput.PaymentMethod == "G Cash")
            {
                if (string.IsNullOrWhiteSpace(OrderInput.GCashNumber))
                {
                    TempData["ErrorMessage"] = "Please enter your GCash number";
                    var viewModel = new PaymentPageViewModel
                    {
                        OrderInput = OrderInput
                    };
                    return View("Payment", viewModel);
                }

                // Validate GCash number (11 digits for Philippines)
                if (OrderInput.GCashNumber.Replace(" ", "").Length != 11)
                {
                    TempData["ErrorMessage"] = "Invalid GCash number. Must be 11 digits.";
                    var viewModel = new PaymentPageViewModel
                    {
                        OrderInput = OrderInput
                    };
                    return View("Payment", viewModel);
                }
            }

            try
            {
                // Parse cart data from hidden field (EXACT same as Razor Page)
                if (string.IsNullOrWhiteSpace(OrderInput.CartData))
                {
                    TempData["ErrorMessage"] = "Your cart is empty";
                    var viewModel = new PaymentPageViewModel
                    {
                        OrderInput = OrderInput
                    };
                    return View("Payment", viewModel);
                }

                var cartItems = JsonSerializer.Deserialize<List<CartItem>>(OrderInput.CartData);
                if (cartItems == null || !cartItems.Any())
                {
                    TempData["ErrorMessage"] = "Your cart is empty";
                    var viewModel = new PaymentPageViewModel
                    {
                        OrderInput = OrderInput
                    };
                    return View("Payment", viewModel);
                }

                // Calculate totals (EXACT same as Razor Page)
                decimal subtotal = cartItems.Sum(item => item.Price * item.Quantity);
                decimal shippingFee = 150;
                decimal totalAmount = subtotal + shippingFee;

                // Generate order number (EXACT same as Razor Page)
                string orderNumber = "ORD" + DateTime.Now.Ticks.ToString().Substring(8);

                // Create order (EXACT same as Razor Page)
                var order = new Order
                {
                    OrderNumber = orderNumber,
                    UserId = userId.Value,
                    FullName = OrderInput.FullName,
                    Address = OrderInput.Address,
                    Landmark = OrderInput.Landmark,
                    Email = OrderInput.Email,
                    ContactNumber = OrderInput.ContactNumber,
                    PaymentMethod = OrderInput.PaymentMethod,
                    Subtotal = subtotal,
                    ShippingFee = shippingFee,
                    TotalAmount = totalAmount,
                    OrderStatus = "Pending",
                    OrderDate = DateTime.Now
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Create order items (EXACT same as Razor Page)
                foreach (var cartItem in cartItems)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.OrderId,
                        ProductId = cartItem.ProductId,
                        ProductTitle = cartItem.Title,
                        Price = cartItem.Price,
                        Quantity = cartItem.Quantity,
                        OptionSelected = cartItem.OptionSelected,
                        Subtotal = cartItem.Price * cartItem.Quantity
                    };

                    _context.OrderItems.Add(orderItem);
                }

                await _context.SaveChangesAsync();

                // Store order ID in session for confirmation page (EXACT same as Razor Page)
                HttpContext.Session.SetInt32("LastOrderId", order.OrderId);
                HttpContext.Session.SetString("LastOrderNumber", order.OrderNumber);

                // Redirect to OrderConfirmation (same as RedirectToPage in Razor Page)
                return RedirectToAction("OrderConfirmation");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while processing your order: " + ex.Message;
                var viewModel = new PaymentPageViewModel
                {
                    OrderInput = OrderInput
                };
                return View("Payment", viewModel);
            }
        }

        // GET: Checkout/OrderConfirmation
        public async Task<IActionResult> OrderConfirmation()
        {
            // Check if user is logged in
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Get the last order ID from session
            var lastOrderId = HttpContext.Session.GetInt32("LastOrderId");
            if (lastOrderId == null)
            {
                return RedirectToAction("Index", "Products");
            }

            // Get the order details
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.OrderId == lastOrderId.Value);

            if (order == null)
            {
                return RedirectToAction("Index", "Products");
            }

            // Clear the session data
            HttpContext.Session.Remove("LastOrderId");
            HttpContext.Session.Remove("LastOrderNumber");

            return View(order);
        }
    }

    #region Input Models and View Models
    // These classes match EXACTLY with the Razor Page code

    /// <summary>
    /// Model for order input from payment form
    /// MATCHES: paymentModel.OrderInputModel from Razor Page
    /// </summary>
    public class OrderInputModel
    {
        [Required(ErrorMessage = "Full name is required")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; }

        public string Landmark { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Contact number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        public string ContactNumber { get; set; }

        [Required(ErrorMessage = "Payment method is required")]
        public string PaymentMethod { get; set; }

        public string CartData { get; set; }

        // For Credit/Debit Card
        public string CardNumber { get; set; }
        public string ExpiryDate { get; set; }
        public string CVV { get; set; }

        // For GCash
        public string GCashNumber { get; set; }
    }

    /// <summary>
    /// View model for payment page
    /// Used to pass OrderInput and error messages to the view
    /// </summary>
    public class PaymentPageViewModel
    {
        public OrderInputModel OrderInput { get; set; } = new OrderInputModel();
        public string ErrorMessage { get; set; }
        public string SuccessMessage { get; set; }
    }

    /// <summary>
    /// Cart item class for JSON deserialization from localStorage
    /// MATCHES: paymentModel.CartItem from Razor Page
    /// </summary>
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string OptionSelected { get; set; }
        public string Image { get; set; }
    }

    #endregion
}