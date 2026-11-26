using System.ComponentModel.DataAnnotations;

namespace ProductInventoryTracker.DTOs;

public class CreateProductDto
{
    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "SKU is required.")]
    [StringLength(50, MinimumLength = 2)]
    public string Sku { get; set; } = string.Empty;

    [Range(0.01, 1_000_000, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }

    [Range(0, 100_000, ErrorMessage = "Quantity cannot be negative.")]
    public int QuantityInStock { get; set; }
}

public class UpdateProductDto
{
    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "SKU is required.")]
    [StringLength(50, MinimumLength = 2)]
    public string Sku { get; set; } = string.Empty;

    [Range(0.01, 1_000_000, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }

    [Range(0, 100_000, ErrorMessage = "Quantity cannot be negative.")]
    public int QuantityInStock { get; set; }
}
