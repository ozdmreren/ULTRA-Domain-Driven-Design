using OrderService.Domain.AggregateModels.BuyerModels;
using OrderService.Domain.Events;
using OrderService.Domain.Exceptions;
using OrderService.Domain.SeedWork;
namespace OrderService.Domain.AggregateModels.OrderModels
{
    public class Order : BaseEntity, IAggregateRoot
    {
        public DateTime OrderDate { get; private set; }
        public string Description { get; private set; }
        public Guid BuyerId { get; private set; }
        public Buyer Buyer { get; private set; } = new Buyer("Cumulayk");
        public Address Address { get; private set; }
        // private int orderStatusId;
        // public OrderStatus OrderStatus { get; private set; }
        public string OrderStatus { get; private set; }
        public ICollection<OrderItem> OrderItems { get; private set; }

        public Order()
        {
            Id = Guid.NewGuid();
            OrderItems = new List<OrderItem>();
        }

        public Order(DateTime orderDate, string description, string userName, string orderStatus, Guid buyerId, Address address, ICollection<OrderItem> orderItems)
        {
            /*
            if (String.IsNullOrEmpty(address.Country) || String.IsNullOrEmpty(address.City) || String.IsNullOrEmpty(address.Street))
            {
                throw new AddressEmptyException("Properties of Address class can not be empty");
            }
            */

            if (orderDate > DateTime.Now)
            {
                throw new OrderDateException("Order date must be lower than now");
            }


            OrderDate = orderDate;
            Description = description ?? throw new ArgumentNullException(nameof(description));
            this.OrderStatus = orderStatus ?? throw new ArgumentNullException(nameof(orderStatus));
            BuyerId = buyerId;
            Address = address ?? throw new ArgumentNullException(nameof(address));
            OrderItems = orderItems ?? throw new ArgumentNullException(nameof(orderItems));

            AddOrderStartedDomainEvent(userName, this);
        }

        public override string ToString()
        {
            return $"OrderDate: {OrderDate}\nBuyerId: {BuyerId}";
        }
        private void AddOrderStartedDomainEvent(string userName, Order order)
        {
            OrderStartedDomainEvent orderStartedDomainEvent = new OrderStartedDomainEvent(userName, order);

            Console.WriteLine(orderStartedDomainEvent.UserName);

            AddDomainEvent(orderStartedDomainEvent);
        }

        public void AddOrderItem(int quantity, float price, int productId)
        {
            OrderItem orderItem = new OrderItem(quantity, price, productId);
            OrderItems.Add(orderItem);
        }
    }
}
