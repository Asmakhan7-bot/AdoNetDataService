using System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebProg.Api.Data;
using WebProg.Api.Models;

namespace WebProg.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(
    ProductRepository repository,
    IMemoryCache cache,
    IConfiguration configuration) : ControllerBase
{
    private const string ProductListCacheKey = "products:all";
    private readonly TimeSpan _cacheDuration = TimeSpan.FromSeconds(
        Math.Clamp(configuration.GetValue("Caching:ProductListExpirationSeconds", 60), 1, 3600));

    [HttpGet]
    public ActionResult<IReadOnlyList<Product>> GetAll()
    {
        var products = cache.GetOrCreate(
            ProductListCacheKey,
            entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = _cacheDuration;
                return ReadProducts(repository.GetProductsDisconnected());
            });

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = repository.GetById(id);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public ActionResult<Product> Create(CreateProductRequest request)
    {
        var product = repository.Create(request);
        cache.Remove(ProductListCacheKey);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Product> Update(int id, UpdateProductRequest request)
    {
        var product = repository.Update(id, request);
        if (product is null)
        {
            return NotFound();
        }

        cache.Remove(ProductListCacheKey);
        return Ok(product);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!repository.Delete(id))
        {
            return NotFound();
        }

        cache.Remove(ProductListCacheKey);
        return NoContent();
    }

    private static IReadOnlyList<Product> ReadProducts(DataSet dataSet)
    {
        var table = dataSet.Tables["Products"]
            ?? throw new InvalidOperationException("The product query did not return a Products table.");

        return table.AsEnumerable()
            .Select(row => new Product(
                row.Field<int>("Id"),
                row.Field<string>("Name")!,
                row.Field<string?>("Description"),
                row.Field<decimal>("Price")))
            .ToArray();
    }
}
