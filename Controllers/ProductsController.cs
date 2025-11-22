using Lab3._1.Data;
using Lab3._1.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab3._1.Controllers;

public class ProductsController : Controller
{
	private readonly StoreDbContext _db;
	private const int PageSize = 6;

	public ProductsController(StoreDbContext db)
	{
		_db = db;
	}

	public async Task<IActionResult> List(string? category, int page = 1)
	{
		var query = _db.Products.AsQueryable();
		if (!string.IsNullOrWhiteSpace(category))
		{
			query = query.Where(p => p.Category == category);
		}

		var totalItems = await query.CountAsync();

		var products = await query
			.OrderBy(p => p.ProductId)
			.Skip((page - 1) * PageSize)
			.Take(PageSize)
			.ToListAsync();

		var vm = new ProductListViewModel
		{
			Products = products,
			CurrentCategory = category,
			PagingInfo = new PagingInfo
			{
				CurrentPage = page,
				ItemsPerPage = PageSize,
				TotalItems = totalItems
			}
		};

		return View(vm);
	}
}


