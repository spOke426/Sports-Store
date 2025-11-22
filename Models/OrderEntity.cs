using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab3._1.Models;

public class OrderEntity
{
	[Key]
	public int OrderId { get; set; }

	[Required]
	public string Name { get; set; } = string.Empty;

	[Required]
	public string Line1 { get; set; } = string.Empty;
	public string? Line2 { get; set; }
	public string? Line3 { get; set; }

	[Required]
	public string City { get; set; } = string.Empty;

	[Required]
	public string Country { get; set; } = string.Empty;

	public bool GiftWrap { get; set; }

	public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

	[Column(TypeName = "decimal(18,2)")]
	public decimal Total { get; set; }

	public List<OrderLineEntity> Lines { get; set; } = new();
}

public class OrderLineEntity
{
	[Key]
	public int OrderLineId { get; set; }

	public int OrderId { get; set; }
	public OrderEntity Order { get; set; } = null!;

	public int ProductId { get; set; }

	// Snapshot fields for receipt
	public string ProductName { get; set; } = string.Empty;

	[Column(TypeName = "decimal(18,2)")]
	public decimal UnitPrice { get; set; }

	public int Quantity { get; set; }

	[Column(TypeName = "decimal(18,2)")]
	public decimal LineTotal { get; set; }
}

