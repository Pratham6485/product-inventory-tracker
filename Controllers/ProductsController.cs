using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductInventoryTracker.Data;
using ProductInventoryTracker.DTOs;
using ProductInventoryTracker.Models;

namespace ProductInventoryTracker.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(AppDbContext context, ILogger<ProductsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // GET: api/products
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        var products = await _context.Products
            .AsNoTracking()
            .OrderByDescending(p => p.CreatedAtUtc)
            .ToListAsync();

        return Ok(products);
    }

    // GET: api/products/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
        {
            return NotFound(new { message = $"Product with ID {id} was not found." });
        }

        return Ok(product);
    }

    // POST: api/products
    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct([FromBody] CreateProductDto dto)
    {
        var normalizedSku = dto.Sku.Trim().ToUpperInvariant();
        var skuExists = await _context.Products.AnyAsync(p => p.Sku == normalizedSku);
        if (skuExists)
        {
            return Conflict(new { message = $"A product with SKU '{normalizedSku}' already exists." });
        }

        var product = new Product
        {
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            Sku = normalizedSku,
            Price = dto.Price,
            QuantityInStock = dto.QuantityInStock,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow
        };

        try
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error while creating product with SKU {Sku}", normalizedSku);
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Failed to save product to database." });
        }
    }

    // PUT: api/products/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto dto)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound(new { message = $"Product with ID {id} was not found." });
        }

        var normalizedSku = dto.Sku.Trim().ToUpperInvariant();
        var duplicateSku = await _context.Products.AnyAsync(p => p.Sku == normalizedSku && p.Id != id);
        if (duplicateSku)
        {
            return Conflict(new { message = $"Another product already uses SKU '{normalizedSku}'." });
        }

        product.Name = dto.Name.Trim();
        product.Description = dto.Description?.Trim();
        product.Sku = normalizedSku;
        product.Price = dto.Price;
        product.QuantityInStock = dto.QuantityInStock;
        product.UpdatedAtUtc = DateTime.UtcNow;

        try
        {
            await _context.SaveChangesAsync();
            return Ok(product);
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error while updating product ID {Id}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Failed to update product in database." });
        }
    }

    // DELETE: api/products/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return NotFound(new { message = $"Product with ID {id} was not found." });
        }

        try
        {
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database error while deleting product ID {Id}", id);
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Failed to delete product from database." });
        }
    }
}
