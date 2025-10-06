using OrderService.Domain.SeedWork;

namespace OrderService.Domain.AggregateModels.OrderModels
{
    public class OrderItem : BaseEntity
    {
        public int Quantity { get; private set; }
        public float Price { get; private set; }
        public int ProductId { get; private set; }

        protected OrderItem() { }

        public OrderItem(int quantity, float price, int productId)
        {
            Quantity = quantity;
            Price = price;
            ProductId = productId;
        }
    }
}
