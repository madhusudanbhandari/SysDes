using InventoryManagement.web.Data;
using InventoryManagement.web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace InventoryManagement.web.Controllers;

public class CartController : Controller
{
    private readonly ApplicationDbContext _context;
    public CartController(ApplicationDbContext context)
    {
        _context=context;
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(Cart model)
    {

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if(!int.TryParse(userId, out var currentUserId))
        {
            return Forbid();
        }

        var product=await _context.Products.FirstOrDefaultAsync(product=>product.Id==model.ProductId);
        if (product == null)
        {
            return NotFound();
        }
            
        var cartItem=new Cart
        {
            ProductId=model.ProductId,
            Quantity=model.Quantity,
            CustomerId=currentUserId,
            TotalAmount=model.Quantity*product.Price
        };

        await _context.Carts.AddAsync(cartItem);
        await _context.SaveChangesAsync();

        TempData["success"]="Item Added to Cart Successfully";
        return RedirectToAction(nameof(AddToCart));
    }
}