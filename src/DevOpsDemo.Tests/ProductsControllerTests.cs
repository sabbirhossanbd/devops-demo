using DevOpsDemo.Api.Controllers;
using Xunit;

namespace DevOpsDemo.Tests;

public class ProductsControllerTests
{
    [Fact]
    public void GetAll_ReturnsAllProducts()
    {
        var controller = new ProductsController();
        var result = controller.GetAll();

        Assert.NotNull(result.Value);
        Assert.Equal(3, result.Value!.Count());
    }

    [Fact]
    public void GetById_ExistingId_ReturnsProduct()
    {
        var controller = new ProductsController();
        var result = controller.GetById(1);

        Assert.NotNull(result.Value);
        Assert.Equal("Keyboard", result.Value!.Name);
    }

    [Fact]
    public void GetById_MissingId_ReturnsNotFound()
    {
        var controller = new ProductsController();
        var result = controller.GetById(999);

        Assert.IsType<Microsoft.AspNetCore.Mvc.NotFoundResult>(result.Result);
    }

    [Fact]
    public void CalculateTotal_SumsAllPrices()
    {
        var products = new List<Product>
        {
            new(1, "A", 10m),
            new(2, "B", 5.5m)
        };

        var total = ProductsController.CalculateTotal(products);

        Assert.Equal(15.5m, total);
    }
}
