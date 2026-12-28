namespace InventoryManagement.web.Models;

public class Cart
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int Quantity { get; set; }
    public decimal TotalAmount { get; set; }

    public int CustomerId { get; set; }
    public User? Customer { get; set; }
}