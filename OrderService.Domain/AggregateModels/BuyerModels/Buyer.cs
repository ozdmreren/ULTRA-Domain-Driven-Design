using OrderService.Domain.SeedWork;

namespace OrderService.Domain.AggregateModels.BuyerModels
{
    // EF Core migration yaparken (database modelini kurarken) entity’leri parametresiz constructor üzerinden instantiate etmeye çalışır.
    public class Buyer : BaseEntity, IAggregateRoot
    {
        public string Name { get; private set; }

        public Buyer() { }
        public Buyer(string name)
        {
            Name = name;
        }
    }
}
