using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Biblioteca.Data;
using Biblioteca.Models;

namespace Biblioteca.Controllers;

public class OrdersController : Controller
{
    private readonly LibraryContext _context;

    public OrdersController(LibraryContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? customerId)
    {
        ViewData["Customers"] = new SelectList(
            _context.Customer.OrderBy(c => c.Name),
            "CustomerID", "Name", customerId);

        var orders = _context.Order
            .Include(o => o.Book)
            .Include(o => o.Customer)
            .AsQueryable();

        if (customerId.HasValue)
            orders = orders.Where(o =>
                o.CustomerID == customerId.Value);

        return View(await orders
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var order = await _context.Order
            .Include(o => o.Book)
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o => o.OrderID == id);

        if (order == null) return NotFound();

        return View(order);
    }

    private void PopulateLists(
        int? customerId = null, int? bookId = null)
    {
        ViewData["CustomerID"] = new SelectList(
            _context.Customer.OrderBy(c => c.Name),
            "CustomerID", "Name", customerId);

        ViewData["BookID"] = new SelectList(
            _context.Book.OrderBy(b => b.Title),
            "ID", "Title", bookId);
    }

    public IActionResult Create()
    {
        PopulateLists();

        return View(new Order
        {
            OrderDate = DateTime.Today
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("CustomerID,BookID,OrderDate")] Order order)
    {
        ModelState.Remove("Customer");
        ModelState.Remove("Book");

        if (ModelState.IsValid)
        {
            _context.Order.Add(order);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        PopulateLists(order.CustomerID, order.BookID);
        return View(order);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var order = await _context.Order.FindAsync(id);

        if (order == null) return NotFound();

        PopulateLists(order.CustomerID, order.BookID);

        return View(order);
    }

    [HttpPost, ActionName("Edit"), ValidateAntiForgeryToken]
    public async Task<IActionResult> EditPost(int? id)
    {
        if (id == null) return NotFound();

        var order = await _context.Order.FindAsync(id);

        if (order == null) return NotFound();

        if (await TryUpdateModelAsync(order, "",
            o => o.CustomerID,
            o => o.BookID,
            o => o.OrderDate))
        {
            ModelState.Remove("Customer");
            ModelState.Remove("Book");
        }

        ModelState.Remove("Customer");
        ModelState.Remove("Book");

        if (ModelState.IsValid)
        {
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        PopulateLists(order.CustomerID, order.BookID);

        return View(order);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var order = await _context.Order
            .Include(o => o.Book)
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o => o.OrderID == id);

        if (order == null) return NotFound();

        return View(order);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var order = await _context.Order.FindAsync(id);

        if (order != null)
        {
            _context.Order.Remove(order);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }
}