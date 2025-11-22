using Lab3._1.Models;

namespace Lab3._1.Services;

public static class SessionCart
{
	private const string CartKey = "Cart";

	public static Cart GetCart(HttpContext httpContext)
	{
		var session = httpContext.Session;
		var cart = session.GetJson<Cart>(CartKey) ?? new Cart();
		return cart;
	}

	public static void SaveCart(HttpContext httpContext, Cart cart)
	{
		httpContext.Session.SetJson(CartKey, cart);
	}

	public static void ClearCart(HttpContext httpContext)
	{
		httpContext.Session.Remove(CartKey);
	}
}


