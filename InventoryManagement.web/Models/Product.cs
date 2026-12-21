using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.web.Models;

public class Product
{
    public int Id{get;set;}

    [Required]
    [StringLength(100)]
    public string Name{get;set;}=string.Empty;
    [Required]
    public decimal Price{get;set;}
    [Required]
    [StringLength(100)]
    public string Company{get;set;}=string.Empty;
    public int CategoryId{get;set;}
    public Category? Category{get;set;}
}