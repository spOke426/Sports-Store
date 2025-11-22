using Lab3._1.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab3._1.Data;

public static class SeedData
{
	public static void EnsurePopulated(StoreDbContext context)
	{
		// Ensure SQLite directory exists (e.g., App_Data)
		try
		{
			var dbPath = context.Database.GetDbConnection().DataSource;
			if (!string.IsNullOrWhiteSpace(dbPath))
			{
				var dir = Path.GetDirectoryName(dbPath);
				if (!string.IsNullOrWhiteSpace(dir) && !Directory.Exists(dir))
				{
					Directory.CreateDirectory(dir);
				}
			}
		}
		catch
		{
			// Ignore path resolution issues; EnsureCreated will still attempt creation
		}

		// Ensure database and all tables are created
		var created = context.Database.EnsureCreated();
		
		// Verify that Orders and OrderLines tables exist
		try
		{
			// Test query to ensure tables exist
			var orderCount = context.Orders.Count();
			var orderLineCount = context.OrderLines.Count();
		}
		catch
		{
			// If tables don't exist, recreate database
			try
			{
				context.Database.EnsureDeleted();
				context.Database.EnsureCreated();
			}
			catch
			{
				// Log error but continue
			}
		}

		// Only seed products if database was just created or products table is empty
		if (!context.Products.Any())
		{
			var products = new List<Product>
			{
				new() { Name = "Skechers Trail Shoes", Category = "Skechers", Description = "Lighweight Comfy for Trail Mountain.", Price = 29.99m, ImagePath = "/SKECHERS PRODUCT/Lightweight-Trail-Running-Shoes-Skechers-GoRun-Razor-Trail-2.png" },
				new() { Name = "Skechers Go Golf Elite 5", Category = "Skechers", Description = "Soft and Comfy Golf Shoes.", Price = 99.99m, ImagePath = "/SKECHERS PRODUCT/Skechers GO GOLF Elite 5 Slip.png" },
				new() { Name = "Skechers Women Slip-in Shoes", Category = "Skechers", Description = "Lighweight Comfy Slip in Shoes.", Price = 39.99m, ImagePath = "/SKECHERS PRODUCT/WOMEN_SLIP-IN_GRY_B.png" },
				new() { Name = "Under Armour Jacket", Category = "Under Armour", Description = "All-weather sports jacket.", Price = 119.99m, ImagePath = "/UNDERARMOR SPORTS PRODUCTS/jacket.png" },
				new() { Name = "Under Armour Cap", Category = "Under Armour", Description = "Classic sports cap.", Price = 24.99m, ImagePath = "/UNDERARMOR SPORTS PRODUCTS/capunderrmor.png" },
				new() { Name = "Under Armour Shoes", Category = "Under Armour", Description = "Cushioned trainers.", Price = 89.99m, ImagePath = "/UNDERARMOR SPORTS PRODUCTS/shoesunder.png" },
				new() { Name = "World Balance Endure Shoes", Category = "World Balance", Description = "Retro-inspired runners.", Price = 79.99m, ImagePath = "/WORLD BALANCE PRODUCT/world-balance-endure-l-gray-black-pink.png" },
				new() { Name = "World Balance Waist-Bag", Category = "World Balance", Description = "Small Waist-Bag for Running.", Price = 109.99m, ImagePath = "/WORLD BALANCE PRODUCT/WBMWAISTBAG2_1_400x.png" },
				new() { Name = "World Balance Field Marshal Shoes", Category = "World Balance", Description = "Classic style sneakers.", Price = 89.99m, ImagePath = "/WORLD BALANCE PRODUCT/WORLD BALANCE FIELD MARSHAL SHOES.png" },
				new() { Name = "World Balance WBM Backpack 10 Men's", Category = "World Balance", Description = "A sleek black backpack with durable fabric.", Price = 129.99m, ImagePath = "/WORLD BALANCE PRODUCT/World Balance WBM Backpack 10 Men's Backpack.png" },
				new() { Name = "World Balance Revelry Men's Athleisure Shoes", Category = "World Balance", Description = "A stylish athleisure shoe featuring a black upper with white accents.", Price = 69.99m, ImagePath = "/WORLD BALANCE PRODUCT/World Balance REVELRY Men's Athleisure Shoes.png" },
				new() { Name = "World Balance Asterion Slippers for Mens", Category = "World Balance", Description = "Sporty slide sandals with cushioned black footbeds and white adjustable straps accented with teal and an orange logo.", Price = 64.99m, ImagePath = "/WORLD BALANCE PRODUCT/WORLD BALANCE ASTERION SLIPPERS FOR MENS.png" }
			};

			context.Products.AddRange(products);
			context.SaveChanges();
		}
	}
}


