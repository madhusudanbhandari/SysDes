using System.Security.Cryptography.X509Certificates;
using InventoryManagement.web.Data;
using InventoryManagement.web.Migrations;
using InventoryManagement.web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace InventoryManagement.web.Controllers;


public class ProductController : Controller
{
    private readonly ApplicationDbContext _context;
    public ProductController(ApplicationDbContext context)
    {
        _context=context;
    }

    private bool IsProductOwner(Product product)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        return int.TryParse(userId, out var currentUserId)
            && product.OwnerId == currentUserId;
    }

   

    
    [Authorize(Roles="Owner")]
    [HttpGet]
    public IActionResult AddCategory()
    {
        return View();
    }

    [Authorize(Roles="Owner")]
    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> AddCategory(Category category)
    {

        if (!ModelState.IsValid)
        {
            return View(category);
        }

        var newCategory=new Category
        {
            Name=category.Name

        };

        _context.Categories.Add(newCategory);
        await _context.SaveChangesAsync();

        TempData["Success"]="Category added successfully";

        return RedirectToAction(nameof(AddCategory));
        
    }

    [HttpGet]
    [Authorize]

    public async Task<IActionResult> GetAllCategories()
    {
        var categories=await _context.Categories.ToListAsync();
        return View(categories);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> GetCategory(int id)
    {
        var category=await _context.Categories.FirstOrDefaultAsync(c=>c.Id==id);
        return View(category);
    }


    [HttpPost]
    [Authorize(Roles="Owner")]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> UpdateCategory(int catId,Category model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        var category=await _context.Categories.FirstOrDefaultAsync(c=>c.Id==catId);

        if (category == null)
        {
            return NotFound();
        }
        

        category.Name=model.Name;
        
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(UpdateCategory));

    }

    [HttpPost]
    [Authorize(Roles="Owner")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category=await _context.Categories.FirstOrDefaultAsync(c=>c.Id==id);
        if (category == null)
        {
            return NotFound();
        }

        var hasProduct=await _context.Products.AnyAsync(p=>p.CategoryId==id);

        if (hasProduct)
        {
            TempData["Error"]="Cannot delete this because it has products associated with it";

            return RedirectToAction(nameof(GetAllCategories));
        }

        _context.Categories.Remove(category);
        TempData["Success"]="Category Deleted Successfully";
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(GetAllCategories));


    }

    [HttpGet]
    [Authorize(Roles="Owner")]
    public async Task<IActionResult> AddProduct()
    {
        await LoadCategories();
        return View();
    }

    [Authorize(Roles="Owner")]
    [HttpPost]
    [ValidateAntiForgeryToken]

    public async Task<IActionResult> AddProduct([Bind("Name,CategoryId,Price,Company")]Product model)
    {
        if (!ModelState.IsValid)
        {
            await LoadCategories();
            return View(model);
        }

        var category=await _context.Categories.AnyAsync(c=>c.Id==model.CategoryId);

        if (!category)
        {
            ModelState.AddModelError(nameof(model.CategoryId),"Please select a valid categoryId");

            await LoadCategories();
            return View(model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out var currentUserId))
        {
            return Forbid();
        }


        var product=new Product
        {
            Name=model.Name,
            CategoryId=model.CategoryId,
            Price=model.Price,
            Company=model.Company,
            OwnerId=currentUserId
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        TempData["Success"]="Product added successfully";

        return RedirectToAction(nameof(GetProductById),new {id=product.Id});


    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAllProducts()
    {
        var products=await _context.Products.Include(p=>p.Category).ToListAsync();
        return View(products);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetProductById(int id)
    {
        var product=await _context.Products
                            .Include(p=>p.Category)
                            .FirstOrDefaultAsync(p=>p.Id==id);

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    [Authorize(Roles="Owner")]
    [HttpGet]
    public async Task<IActionResult> UpdateProduct(int id)
    {
        var product=await _context.Products
                            .Include(p=>p.Category)
                            .FirstOrDefaultAsync(p=>p.Id==id);

        if (product == null)
        {
            return NotFound();
        }

        await LoadCategories(product.CategoryId);

        return View(product);
    }

[HttpPost]
[Authorize(Roles="Owner")]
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

        if (!IsProductOwner(product))
        {
            return Forbid();
        }

    product.Name = model.Name;
    product.CategoryId = model.CategoryId;
    product.Company = model.Company;
    product.Price = model.Price;

    await _context.SaveChangesAsync();

    TempData["Success"] = "Product updated successfully.";

    return RedirectToAction(nameof(GetAllProducts));
}

    [Authorize(Roles="Owner")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product=await _context.Products.FirstOrDefaultAsync(p=>p.Id==id);

        if (product == null)
        {
            return NotFound();
        }

        if (!IsProductOwner(product))
        {
            return Forbid();
        }

         _context.Remove(product);
        await _context.SaveChangesAsync();

        TempData["Success"]="Product deleted successfullr";

        return RedirectToAction(nameof(GetAllProducts));
    }

    [HttpPost]
    [Authorize(Roles="Owner")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStock(int productId, int qty,string operation)
    {
        var product=await _context.Products.FirstOrDefaultAsync(p=>p.Id==productId);
        if (product == null)
        {
            return NotFound();
        }
        if (!IsProductOwner(product))
        {
            return Forbid();
        }

        TransactionType type;
        if (qty <= 0)
        {
            TempData["Error"]="Quantity cannot be 0 or less";
            return RedirectToAction(nameof(GetAllProducts));
        }

        if (operation == "Sell")
        {
            if (qty > product.StockQuantity)
            {   
                product.TransactionTime=DateTime.UtcNow;
                TempData["Error"]="Cannot sell more then available";
                return RedirectToAction(nameof(GetAllProducts));
            }
            product.StockQuantity-=qty;
            product.TotalSales-=qty;
            type=TransactionType.Sale;

        }else if (operation == "Buy")
        {
            type=TransactionType.Purchase;
            product.TotalPurchase+=qty;
            product.TransactionTime=DateTime.UtcNow;
            product.StockQuantity+=qty;
        }
        else
        {
            TempData["Error"]="Invalid operation";
            return RedirectToAction(nameof(GetAllProducts));
        }

        var transaction = new Transaction
            {
                ProductId = productId,
                Type = type,
                Quantity = qty,
                UnitPrice = product.Price,
                TotalAmount = qty * product.Price,
                TransactionDate = DateTime.UtcNow
            };

        

        await _context.Transactions.AddAsync(transaction);

        await _context.SaveChangesAsync();

        
        TempData["Success"]=" Stock and Transaction updated successfully";

        return RedirectToActionPermanent(nameof(GetAllProducts));

        
    }

    private async Task LoadCategories(int? selectedCategoryId=null)
    {
        var categories=await _context.Categories
            .OrderBy(c=>c.Name)
            .ToListAsync();

        ViewBag.Categories=new SelectList(categories,"Id","Name",selectedCategoryId);
    }
    
}