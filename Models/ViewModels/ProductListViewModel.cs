namespace Lab3._1.Models.ViewModels;

public class PagingInfo
{
	public int CurrentPage { get; set; }
	public int ItemsPerPage { get; set; }
	public int TotalItems { get; set; }
	public int TotalPages => (int)Math.Ceiling((decimal)TotalItems / ItemsPerPage);
}

public class ProductListViewModel
{
	public IEnumerable<Lab3._1.Models.Product> Products { get; set; } = Enumerable.Empty<Lab3._1.Models.Product>();
	public PagingInfo PagingInfo { get; set; } = new();
	public string? CurrentCategory { get; set; }
}


