using Lab3._1.Models;
using Lab3._1.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab3._1.ViewComponents;

public class CartSummaryViewComponent : ViewComponent
{
	public IViewComponentResult Invoke()
	{
		var cart = SessionCart.GetCart(HttpContext);
		return View(cart);
	}
}


