namespace OrderService.Domain.Exceptions
{
    public class OrderDateException : Exception
    {
        public OrderDateException() { }
        public OrderDateException(string message) : base(message) { }
    }
}
