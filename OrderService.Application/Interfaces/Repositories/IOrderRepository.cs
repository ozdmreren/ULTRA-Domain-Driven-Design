using OrderService.Domain.AggregateModels.OrderModels;

namespace OrderService.Application.Interfaces.Repositories
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
    }
}
