using Microsoft.AspNetCore.Mvc;

namespace DevOpsDemo.Api.Controllers;

public record Product(int Id, string Name, decimal Price);

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly List<Product> Products = new()
    {
        new Product(1, "Keyboard", 25.50m),
        new Product(2, "Mouse", 12.99m),
        new Product(3, "Monitor", 149.00m)
    };

    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll() => Products;

    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = Products.FirstOrDefault(p => p.Id == id);
        return product is null ? NotFound() : product;
    }

    [HttpGet("total")]
    public ActionResult<decimal> GetTotalValue()
    {
        return Ok(CalculateTotal(Products));
    }

    public static decimal CalculateTotal(IEnumerable<Product> products)
        => products.Sum(p => p.Price);
}
