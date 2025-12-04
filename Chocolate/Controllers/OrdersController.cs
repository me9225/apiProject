using Chocolate.Models;
using Chocolate.Repositories;
using Chocolate.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

namespace Chocolate.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        
        private readonly IOrderService _orderService;
        private readonly IOrdersRepository _orderRepository;

        public OrdersController(IOrderService orderService, IOrdersRepository ordersRepository)
        {
            _orderService = orderService;
            _orderRepository = ordersRepository;
        }

        [HttpGet]

        [Route("GetOrderWithProducts")]
        public IActionResult GetOrderWithProducts()
        {
            return Ok(_orderService.GetOrderWithProducts());
        }
        [HttpPost]

        [Route("addOrder")]
        public IActionResult addOrder(Orders order)
        {
            return Ok(_orderService.addOrder(order));
        }


    }
}
