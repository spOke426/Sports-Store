using Lab3._1.Data;
using Lab3._1.Models;
using Lab3._1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab3._1.Controllers;

public class CartController : Controller
{
	private readonly StoreDbContext _db;

	public CartController(StoreDbContext db)
	{
		_db = db;
	}

	public IActionResult Index(string? returnUrl = null)
	{
		var cart = SessionCart.GetCart(HttpContext);
		ViewBag.ReturnUrl = returnUrl ?? Url.Action("List", "Products");
		return View(cart);
	}

	[HttpPost]
	public async Task<IActionResult> AddToCart(int productId, string? returnUrl)
	{
		var product = await _db.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
		if (product != null)
		{
			var cart = SessionCart.GetCart(HttpContext);
			cart.AddItem(product, 1);
			SessionCart.SaveCart(HttpContext, cart);
		}
		return RedirectToAction("Index", new { returnUrl });
	}

	[HttpGet]
	public async Task<IActionResult> Add(int productId, string? returnUrl, int quantity = 1)
	{
		var product = await _db.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
		if (product != null)
		{
			var cart = SessionCart.GetCart(HttpContext);
			if (quantity < 1) quantity = 1;
			cart.AddItem(product, quantity);
			SessionCart.SaveCart(HttpContext, cart);
			TempData["CartMessage"] = $"{product.Name} ×{quantity} added to cart.";
		}
		return RedirectToAction("Index", new { returnUrl = returnUrl ?? Url.Action("List", "Products") });
	}

	[HttpPost]
	public IActionResult RemoveFromCart(int productId, string? returnUrl)
	{
		var cart = SessionCart.GetCart(HttpContext);
		var line = cart.Lines.FirstOrDefault(l => l.Product.ProductId == productId);
		if (line != null)
		{
			cart.RemoveLine(line.Product);
			SessionCart.SaveCart(HttpContext, cart);
		}
		return RedirectToAction("Index", new { returnUrl });
	}
}


