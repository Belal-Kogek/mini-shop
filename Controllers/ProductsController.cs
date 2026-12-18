using Microsoft.AspNetCore.Mvc;
using Shop.Models;

namespace Shop.Controllers;

public class ProductsController : Controller
{
    private static readonly List<Product> _products = new List<Product>
    {
        new Product
        {
            Id = 1,
            Name = "Laptop",
            Price = 25000,
            Category = "Electronics",
            Description = "15.6-inch laptop suitable for coding, studying, and everyday work."
        },
        new Product
        {
            Id = 2,
            Name = "Wireless Mouse",
            Price = 450,
            Category = "Accessories",
            Description = "Comfortable wireless mouse with fast USB receiver connection."
        },
        new Product
        {
            Id = 3,
            Name = "Keyboard",
            Price = 1200,
            Category = "Accessories",
            Description = "Compact keyboard with tactile keys for comfortable typing."
        },
        new Product
        {
            Id = 4,
            Name = "Monitor",
            Price = 8500,
            Category = "Electronics",
            Description = "27-inch Full HD monitor with sharp colors for work and media."
        },
        new Product
        {
            Id = 5,
            Name = "Headphones",
            Price = 950,
            Category = "Audio",
            Description = "Over-ear headphones with clear sound and soft ear cushions."
        }
    };

    public IActionResult Index(string? search, string? category)
    {
        IEnumerable<Product> results = _products;

        if (!string.IsNullOrWhiteSpace(search))
        {
            results = results.Where(p =>
                p.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                p.Category.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            results = results.Where(p =>
                p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        ViewBag.Search = search;
        ViewBag.Category = category;
        ViewBag.Categories = _products.Select(p => p.Category).Distinct().ToList();

        return View(results.ToList());
    }

    public IActionResult Details(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }
}
