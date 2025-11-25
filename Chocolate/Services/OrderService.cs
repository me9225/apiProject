using Chocolate.Models;
using Chocolate.Repositories;

namespace Chocolate.Services
{
    public class OrderService
    {
        private readonly OrdersRepository _repository = new();


        public dynamic GetOrderWithProducts()
        {
            return _repository.GetOrderWithProducts();
        }
        public dynamic addOrder(Orders order)
        {
            return _repository.addOrder(order);
        }
    }
}
