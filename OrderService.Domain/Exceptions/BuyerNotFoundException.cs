namespace OrderService.Domain.Exceptions
{
    public class BuyerNotFoundException : Exception
    {
        public BuyerNotFoundException() : base() { }
        public BuyerNotFoundException(string message) : base(message) { }
    }
}
