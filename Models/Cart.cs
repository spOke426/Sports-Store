using System.Text.Json.Serialization;

namespace Lab3._1.Models;

public class CartLine
{
	public int CartLineId { get; set; }
	public Product Product { get; set; } = new();
	public int Quantity { get; set; }
}

public class Cart
{
	// Public property for JSON serialization
	[JsonPropertyName("lines")]
	public List<CartLine> LinesList { get; set; } = new();

	// Read-only property for accessing lines
	[JsonIgnore]
	public IReadOnlyCollection<CartLine> Lines => (LinesList ??= new List<CartLine>()).AsReadOnly();

	public void AddItem(Product product, int quantity)
	{
		if (LinesList == null)
			LinesList = new List<CartLine>();
			
		var line = LinesList.FirstOrDefault(l => l.Product.ProductId == product.ProductId);
		if (line == null)
		{
			LinesList.Add(new CartLine { Product = product, Quantity = quantity });
		}
		else
		{
			line.Quantity += quantity;
		}
	}

	public void RemoveLine(Product product)
	{
		if (LinesList == null)
			return;
			
		LinesList.RemoveAll(l => l.Product.ProductId == product.ProductId);
	}

	public decimal ComputeTotalValue()
	{
		if (LinesList == null || LinesList.Count == 0)
			return 0;
			
		return LinesList.Sum(l => l.Product.Price * l.Quantity);
	}

	public void Clear()
	{
		if (LinesList != null)
			LinesList.Clear();
	}
}


