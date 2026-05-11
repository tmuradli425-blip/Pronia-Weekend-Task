using Microsoft.AspNetCore.Mvc;
using Pronia_Weekend_Task.DAL;

namespace Pronia_Weekend_Task.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;
    public HomeController(AppDbContext context)
    {
        _context = context;
    }
    public IActionResult Index()
    {
        var products = _context.Products.ToList();
        return View(products);
    }
}
