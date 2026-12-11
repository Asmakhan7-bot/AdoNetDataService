using System.ComponentModel.DataAnnotations;

namespace WebProg.Api.Models;

public sealed class CreateOrderRequest
{
    [Required]
    [StringLength(200)]
    public string CustomerName { get; init; } = string.Empty;

    [Required]
    [MinLength(1)]
    public List<CreateOrderItemRequest> Items { get; init; } = [];
}

public sealed class CreateOrderItemRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; init; }

    [Range(1, 100000)]
    public int Quantity { get; init; }
}
