using System.ComponentModel.DataAnnotations;

namespace InventoryApi.DTOs;

public class UpdateProductRequest
{
    [Required, StringLength(120, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(0.01, 1_000_000)]
    public decimal Price { get; set; }

    [Range(0, 1_000_000)]
    public int Quantity { get; set; }
}
