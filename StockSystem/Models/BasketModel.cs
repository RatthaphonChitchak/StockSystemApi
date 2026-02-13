using System.ComponentModel.DataAnnotations;

public class BasketModel
{
    [Key]
    public Guid ProductId { get; set; }
    public string ProductNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public int Status { get; set; }
    public string ProductRelate { get; set; } = string.Empty;
}
