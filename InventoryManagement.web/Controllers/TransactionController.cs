using InventoryManagement.web.Data;
using InventoryManagement.web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.web.Controllers;

[Authorize]
public class TransactionController : Controller
{
    private readonly ApplicationDbContext _context;

    public TransactionController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> ViewTransactionHistory(
        int productId,
        DateTime? from,
        DateTime? to)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null)
            return NotFound();

        if (from.HasValue && to.HasValue &&
            from.Value.Date > to.Value.Date)
        {
            return BadRequest("From date cannot be later than To date.");
        }

        var query = _context.Transactions
            .Where(t => t.ProductId == productId);

        if (from.HasValue)
        {
            var startDate = DateTime.SpecifyKind(
                from.Value.Date,
                DateTimeKind.Utc);

            query = query.Where(t =>
                t.TransactionDate >= startDate);
        }

        if (to.HasValue)
        {
            var endDate = DateTime.SpecifyKind(
                to.Value.Date.AddDays(1),
                DateTimeKind.Utc);

            query = query.Where(t =>
                t.TransactionDate < endDate);
        }

        var transactions = await query
            .OrderByDescending(t => t.TransactionDate)
            .ToListAsync();

        var report = new TransactionReportViewModel
        {
            ProductId = product.Id,
            ProductName = product.Name,
            DateFrom = from,
            DateTo = to,

            Transactions = transactions,

            TotalSales = transactions
                .Where(t => t.Type == TransactionType.Sale)
                .Sum(t => t.Quantity),

            TotalPurchase = transactions
                .Where(t => t.Type == TransactionType.Purchase)
                .Sum(t => t.Quantity),

            TotalSalesAmount = transactions
                .Where(t => t.Type == TransactionType.Sale)
                .Sum(t => t.TotalAmount),

            TotalPurchaseAmount = transactions
                .Where(t => t.Type == TransactionType.Purchase)
                .Sum(t => t.TotalAmount)
        };

        return View(report);
    }
}