using OrderService.Domain.AggregateModels.OrderModels;

namespace OrderService.WebApi.Services.DTOs
{
    public sealed record OrderDTO(DateTime OrderDate, string Description, string Username, Guid BuyerId, Address Address, List<OrderItemDTO> OrderItems, string OrderStatus = "submitted");
}
