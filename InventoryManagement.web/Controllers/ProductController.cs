using InventoryManagement.web.Data;
using InventoryManagement.web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace InventoryManagement.web.Controllers;

public class ProductController : Controller
{
    private readonly ApplicationDbContext _context;
    public ProductController(ApplicationDbContext context)
    {
        _context=context;
    }

    
    [Authorize]
    [HttpGet]
    public IActionResult AddCategory()
    {
        return View();
    }

    [Authorize]
    [HttpPost]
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
    public async Task<IActionResult> AddProduct()
    {
        await LoadCategories();
        return View();
    }

    [Authorize]
    [HttpPost]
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

        var product=new Product
        {
            Id=model.Id,
            Name=model.Name,
            CategoryId=model.CategoryId,
            Price=model.Price,
            Company=model.Company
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

    private async Task LoadCategories()
    {
        var categories=await _context.Categories
            .OrderBy(c=>c.Name)
            .ToListAsync();

        ViewBag.Categories=new SelectList(categories,"Id","Name");
    }
    
}