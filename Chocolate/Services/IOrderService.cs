using Chocolate.Models;

namespace Chocolate.Services
{
    public interface IOrderService
    {
        dynamic addOrder(Orders order);
        dynamic GetOrderWithProducts();
    }
}