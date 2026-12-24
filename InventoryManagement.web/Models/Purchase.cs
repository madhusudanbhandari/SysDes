namespace InventoryManagement.web.Models;


public class Purchase
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime PurchaseDate { get; set; }

    public int CustmerId{get;set;}
    public User? Customer { get; set; }
}