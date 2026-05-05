using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BooksFinal.Data;
using BooksFinal.Models;

public class OrdersController : Controller
{
    private readonly ApplicationDbContext _context;

    public OrdersController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var orders = await _context.Orders
            .Include(o => o.OrderDetails)
            .ThenInclude(od => od.Book)
            .ToListAsync();

        return View(orders);
    }

    public async Task<IActionResult> PlaceOrder()
    {
        var cart = await _context.CartItems
            .Include(c => c.Book)
            .ToListAsync();

        if (!cart.Any())
        {
            return RedirectToAction("Index", "Cart");
        }

        var order = new Order
        {
            OrderDate = DateTime.Now,
            OrderDetails = new List<OrderDetail>()
        };

        foreach (var item in cart)
        {
            order.OrderDetails.Add(new OrderDetail
            {
                BookId = item.BookId,
                Quantity = item.Quantity
            });
        }

        _context.Orders.Add(order);
        _context.CartItems.RemoveRange(cart);

        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }
}