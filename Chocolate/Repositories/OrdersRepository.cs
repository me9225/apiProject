using Chocolate.Data;
using Chocolate.Models;
using Microsoft.EntityFrameworkCore;

namespace Chocolate.Repositories
{
    public class OrdersRepository
    {
        ShopContext context = ShopContextFactory.CreateContext();
        public dynamic GetOrderWithProducts()
        {
            var order = context.Orders
                    .Include(x => x.produtsList)
                    .Select(a => new
                    {
                        a.Id,
                        Products = a.produtsList
                        .Where(p => p.isDeleted != true)
                        .Select(c => c.Name)
                    }).ToList();


            return order;
        }

        public Orders addOrder(Orders order)
        {
            
            context.Orders.Add(order);
            context.SaveChanges();
            return order;
        }
        //public bool deleteOrderById(int Id)
        //{
        //    var product = context.Products
        //                    .Where(o => o.Id == Id)
        //                    .ToList();
            
        //    context.Delete(product[0]);
        //    return product[0];
        //}

    }
}
