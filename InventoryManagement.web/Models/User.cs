namespace InventoryManagement.web.Models;

public class User
{
    public int Id{get;set;}
    public string Name{get;set;}=string.Empty;
    public string Email{get;set;}=string.Empty;
    public string Password{get;set;}=string.Empty;
    public UserRole Role{get;set;}

    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
    public ICollection<Product> Products { get; set; } = new List<Product>();
    public ICollection<Cart> Carts{get;set;}=new List<Cart>();

}