using System.ComponentModel.DataAnnotations;

namespace Lab3._1.Models;

public class Order
{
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
}


