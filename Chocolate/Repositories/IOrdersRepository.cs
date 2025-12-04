using Chocolate.Models;

namespace Chocolate.Repositories
{
    public interface IOrdersRepository
    {
        Orders addOrder(Orders order);
        dynamic GetOrderWithProducts();
    }
}