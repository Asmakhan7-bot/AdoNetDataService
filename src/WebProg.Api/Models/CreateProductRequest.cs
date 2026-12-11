using System.ComponentModel.DataAnnotations;

namespace WebProg.Api.Models;

public sealed class CreateProductRequest
{
    [Required]
    [StringLength(200)]
    public string Name { get; init; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; init; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal Price { get; init; }
}
