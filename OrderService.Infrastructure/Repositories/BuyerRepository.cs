using OrderService.Application.Interfaces.Repositories;
using OrderService.Domain.AggregateModels.BuyerModels;
using OrderService.Infrastructure.Context;

namespace OrderService.Infrastructure.Repositories
{
    public class BuyerRepository : GenericRepository<Buyer>, IBuyerRepository
    {
        public BuyerRepository(OrderDbContext context) : base(context)
        {
        }
    }
}
