using Lab3._1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab3._1.ViewComponents;

public class NavigationMenuViewComponent : ViewComponent
{
	private readonly StoreDbContext _db;
	public NavigationMenuViewComponent(StoreDbContext db) => _db = db;

	public async Task<IViewComponentResult> InvokeAsync(string? currentCategory)
	{
		ViewBag.CurrentCategory = currentCategory;
		var categories = await _db.Products
			.Select(p => p.Category)
			.Distinct()
			.OrderBy(c => c)
			.ToListAsync();
		return View(categories);
	}
}


