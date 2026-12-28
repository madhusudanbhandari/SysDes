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
    [Required]
    public int TotalSales{get;set;}
    public int TotalPurchase{get;set;}

    public DateTime TransactionTime{get;set;}
    public int StockQuantity{get;set;}
    public int CategoryId{get;set;}
    public Category? Category{get;set;}

    public int? OwnerId{get;set;}
    public User? Owner{get;set;}

    public ICollection<Cart> Carts{get;set;}=new List<Cart>();

}