using Lab3._1.Data;
using Lab3._1.Models;
using Lab3._1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab3._1.Controllers;

public class OrderController : Controller
{
	private readonly StoreDbContext _db;
	public OrderController(StoreDbContext db) => _db = db;

	[HttpGet]
	public IActionResult Checkout()
	{
		ViewBag.Cart = SessionCart.GetCart(HttpContext);
		return View(new Order());
	}

	[HttpPost]
	public async Task<IActionResult> Checkout(Order order)
	{
		var cart = SessionCart.GetCart(HttpContext);
		
		// Check if cart is empty
		if (cart == null || !cart.Lines.Any())
		{
			ModelState.AddModelError(string.Empty, "Sorry, your cart is empty!");
			ViewBag.Cart = cart ?? new Cart();
			return View(order);
		}

		// Validate model state
		if (!ModelState.IsValid)
		{
			ViewBag.Cart = cart;
			return View(order);
		}

		try
		{
			// Ensure database is created
			await _db.Database.EnsureCreatedAsync();

			// Create order entity
			var entity = new OrderEntity
			{
				Name = order.Name,
				Line1 = order.Line1,
				Line2 = order.Line2,
				Line3 = order.Line3,
				City = order.City,
				Country = order.Country,
				GiftWrap = order.GiftWrap,
				CreatedAtUtc = DateTime.UtcNow,
				Lines = new List<OrderLineEntity>()
			};

			// Add order lines
			foreach (var line in cart.Lines)
			{
				if (line.Product != null)
				{
					entity.Lines.Add(new OrderLineEntity
					{
						ProductId = line.Product.ProductId,
						ProductName = line.Product.Name,
						UnitPrice = line.Product.Price,
						Quantity = line.Quantity,
						LineTotal = line.Product.Price * line.Quantity
					});
				}
			}

			// Calculate total
			entity.Total = entity.Lines.Sum(l => l.LineTotal);

			// Save order to database
			_db.Orders.Add(entity);
			await _db.SaveChangesAsync();

			// Clear cart after successful order
			cart.Clear();
			SessionCart.SaveCart(HttpContext, cart);

			// Redirect to completed page
			return RedirectToAction(nameof(Completed), new { id = entity.OrderId });
		}
		catch (Exception ex)
		{
			// Log error and show user-friendly message
			ModelState.AddModelError(string.Empty, $"An error occurred while processing your order. Please try again. Error: {ex.Message}");
			ViewBag.Cart = cart;
			return View(order);
		}
	}

	public async Task<IActionResult> Completed(int id)
	{
		var order = await _db.Orders
			.Include(o => o.Lines)
			.FirstOrDefaultAsync(o => o.OrderId == id);
		if (order == null) return RedirectToAction("List", "Products");
		return View(order);
	}
}


