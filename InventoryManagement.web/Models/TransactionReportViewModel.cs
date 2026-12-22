namespace InventoryManagement.web.Models;

public class TransactionReportViewModel
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public DateTime? DateFrom { get; set; }

    public DateTime? DateTo { get; set; }

    public int TotalSales { get; set; }

    public int TotalPurchase { get; set; }

    public decimal TotalSalesAmount { get; set; }

    public decimal TotalPurchaseAmount { get; set; }

    public List<Transaction> Transactions { get; set; } = new();
}