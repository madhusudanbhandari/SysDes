
using System.Security.Claims;
using InventoryManagement.web.Data;
using InventoryManagement.web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.web.Controllers;

[Authorize(Roles = "Owner")]
public class OwnerController : Controller
{
    private readonly ApplicationDbContext _context;

    public OwnerController(ApplicationDbContext context)
    {
        _context = context;
    }

    private bool IsProductOwner(Product product)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.TryParse(userId, out var currentUserId)
            && product.OwnerId == currentUserId;
    }
    private bool TryGetCurrentOwnerId(out int ownerId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(userId, out ownerId);
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult AddCategory()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddCategory(Category category)
    {
        if (!ModelState.IsValid)
        {
            return View(category);
        }

        var newCategory = new Category
        {
            Name = category.Name
        };

        _context.Categories.Add(newCategory);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Category added successfully.";

        return RedirectToAction(nameof(GetAllCategories));
    }

    [HttpGet]
    public async Task<IActionResult> GetAllCategories()
    {
        var categories = await _context.Categories
            .OrderBy(c => c.Name)
            .ToListAsync();

        return View(categories);
    }

    [HttpGet]
    public async Task<IActionResult> GetCategory(int id)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    [HttpGet]
    public async Task<IActionResult> UpdateCategory(int id)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
        {
            return NotFound();
        }

        return View(category);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCategory(int catId, Category model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == catId);

        if (category == null)
        {
            return NotFound();
        }

        category.Name = model.Name;

        await _context.SaveChangesAsync();

        TempData["Success"] = "Category updated successfully.";

        return RedirectToAction(nameof(GetAllCategories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category == null)
        {
            return NotFound();
        }

        var hasProducts = await _context.Products
            .AnyAsync(p => p.CategoryId == id);

        if (hasProducts)
        {
            TempData["Error"] =
                "Cannot delete this category because products are associated with it.";

            return RedirectToAction(nameof(GetAllCategories));
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Category deleted successfully.";

        return RedirectToAction(nameof(GetAllCategories));
    }

    [HttpGet]
    public async Task<IActionResult> AddProduct()
    {
        await LoadCategories();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddProduct(
        [Bind("Name,CategoryId,Price,Company")] Product model)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategories(model.CategoryId);
            return View(model);
        }

        var categoryExists = await _context.Categories
            .AnyAsync(c => c.Id == model.CategoryId);

        if (!categoryExists)
        {
            ModelState.AddModelError(
                nameof(model.CategoryId),
                "Please select a valid category."
            );

            await LoadCategories(model.CategoryId);
            return View(model);
        }

        if (!TryGetCurrentOwnerId(out var ownerId))
        {
            return Forbid();
        }

        var product = new Product
        {
            Name = model.Name,
            CategoryId = model.CategoryId,
            Price = model.Price,
            Company = model.Company,
            OwnerId = ownerId,
            StockQuantity = 0,
            TotalSales = 0,
            TotalPurchase = 0,
            TransactionTime = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Product added successfully.";

        return RedirectToAction(
            nameof(GetProductById),
            new { id = product.Id }
        );
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
    {
        if (!TryGetCurrentOwnerId(out var ownerId))
        {
            return Forbid();
        }

        var products = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.OwnerId == ownerId)
            .ToListAsync();

        return View(products);
    }

    [HttpGet]
    public async Task<IActionResult> GetProductById(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        if (!IsProductOwner(product))
        {
            return Forbid();
        }

        return View(product);
    }

    [HttpGet]
    public async Task<IActionResult> UpdateProduct(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        if (!IsProductOwner(product))
        {
            return Forbid();
        }

        await LoadCategories(product.CategoryId);

        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProduct(int id, Product model)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategories(model.CategoryId);
            return View(model);
        }

        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        if (!IsProductOwner(product))
        {
            return Forbid();
        }

        var categoryExists = await _context.Categories
            .AnyAsync(c => c.Id == model.CategoryId);

        if (!categoryExists)
        {
            ModelState.AddModelError(
                nameof(model.CategoryId),
                "Please select a valid category."
            );

            await LoadCategories(model.CategoryId);
            return View(model);
        }

        product.Name = model.Name;
        product.CategoryId = model.CategoryId;
        product.Company = model.Company;
        product.Price = model.Price;

        await _context.SaveChangesAsync();

        TempData["Success"] = "Product updated successfully.";

        return RedirectToAction(nameof(GetAllProducts));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return NotFound();
        }

        if (!IsProductOwner(product))
        {
            return Forbid();
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Product deleted successfully.";

        return RedirectToAction(nameof(GetAllProducts));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStock(
        int productId,
        int qty,
        string operation)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null)
        {
            return NotFound();
        }

        if (!IsProductOwner(product))
        {
            return Forbid();
        }

        if (qty <= 0)
        {
            TempData["Error"] = "Quantity must be greater than zero.";
            return RedirectToAction(nameof(GetAllProducts));
        }

        var transactionTime = DateTime.UtcNow;
        TransactionType type;

        if (string.Equals(
            operation,
            "Sell",
            StringComparison.OrdinalIgnoreCase))
        {
            if (qty > product.StockQuantity)
            {
                TempData["Error"] =
                    "Cannot sell more than the available stock.";

                return RedirectToAction(nameof(GetAllProducts));
            }

            product.StockQuantity -= qty;
            product.TotalSales += qty;

            type = TransactionType.Sale;
        }
        else if (string.Equals(
            operation,
            "Buy",
            StringComparison.OrdinalIgnoreCase))
        {
            product.StockQuantity += qty;
            product.TotalPurchase += qty;

            type = TransactionType.Purchase;
        }
        else
        {
            TempData["Error"] = "Invalid operation.";
            return RedirectToAction(nameof(GetAllProducts));
        }

        product.TransactionTime = transactionTime;

        var transaction = new Transaction
        {
            ProductId = productId,
            Type = type,
            Quantity = qty,
            UnitPrice = product.Price,
            TotalAmount = qty * product.Price,
            TransactionDate = transactionTime
        };

        _context.Transactions.Add(transaction);

        await _context.SaveChangesAsync();

        TempData["Success"] =
            "Stock and transaction updated successfully.";

        return RedirectToAction(nameof(GetAllProducts));
    }

    private async Task LoadCategories(int? selectedCategoryId = null)
    {
        var categories = await _context.Categories
            .OrderBy(c => c.Name)
            .ToListAsync();

        ViewBag.Categories = new SelectList(
            categories,
            "Id",
            "Name",
            selectedCategoryId
        );
    }
}
