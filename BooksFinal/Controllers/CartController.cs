using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BooksFinal.Data;
using BooksFinal.Models;

public class CartController : Controller
{
    private readonly ApplicationDbContext _context;

    public CartController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var cart = await _context.CartItems.Include(c => c.Book).ToListAsync();
        return View(cart);
    }

    public async Task<IActionResult> Add(int bookid)
    {
        var item = await _context.CartItems.FirstOrDefaultAsync(c => c.BookId == bookid);

        if (item == null)
        {
            _context.CartItems.Add(new CartItem
            {
                BookId = bookid,
                Quantity = 1
            });
        }
        else
        {
            item.Quantity++;
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Remove(int id)
    {
        var item = await _context.CartItems.FindAsync(id);
        if (item != null)
        {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }
}