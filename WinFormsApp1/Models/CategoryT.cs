using System.ComponentModel.DataAnnotations;

public class CategoryT
{
    [Key]
    public int CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string? CategoryDescription { get; set; }
}