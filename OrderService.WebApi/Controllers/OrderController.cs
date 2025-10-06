using Microsoft.AspNetCore.Mvc;
using OrderService.Application.Interfaces.Repositories;
using OrderService.Domain.AggregateModels.OrderModels;
using OrderService.WebApi.Services.DTOs;
using System.Net;
using OrderVM = OrderService.WebApi.Domain.Models.ViewModels.Order;

namespace OrderService.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepository orderRepository;
        public OrderController(IOrderRepository orderRepository)
        {
            this.orderRepository = orderRepository;
        }
        [HttpPost]
        [Route("/ordering")]
        [ProducesResponseType(typeof(Order), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> PostAsync([FromBody] OrderDTO order)
        {
            Order newOrder = new Order(order.OrderDate, order.Description, order.Username, order.OrderStatus, order.BuyerId, order.Address, order.OrderItems.Select(oi => new OrderItem(oi.Quantity, oi.Price, oi.ProductId)).ToList());

            Console.WriteLine(newOrder);

            orderRepository.Add(newOrder);
            await orderRepository.UnitOfWork.SaveEntitiesAsync();

            return Ok(new { OrderCreated = newOrder });
        }

        [HttpGet]
        [Route("/get")]
        [ProducesResponseType(typeof(OrderVM), (int)HttpStatusCode.OK)]
        public IActionResult GetById([FromQuery] Guid id)
        {
            var order = orderRepository.GetById(id);
            OrderVM orderVM = new OrderVM(order.Buyer.Name, order.Description);
            return Ok(new { ViewModel = orderVM });
        }
    }
}
