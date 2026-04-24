using System.ComponentModel.DataAnnotations;

public class GroceryItemT
{
    [Key]
    public int ProductId { get; set; }
    public int CategoryId { get; set; }
    public string? ProdName { get; set; }
    public decimal Price { get; set; }
}