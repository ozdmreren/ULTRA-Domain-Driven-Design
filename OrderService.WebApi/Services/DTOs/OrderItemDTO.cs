namespace OrderService.WebApi.Services.DTOs
{
    public sealed record OrderItemDTO(int Quantity, float Price, int ProductId);
}
