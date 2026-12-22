namespace InventoryManagement.web.Models;

public enum TransactionType
{
    Purchase = 1,
    Sale = 2
}

public class Transaction
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public TransactionType Type { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime TransactionDate { get; set; }
        = DateTime.UtcNow;
}