using Chocolate.DTO;
using Chocolate.Models;

namespace Chocolate.Services
{
    public interface IProductService
    {
        Products[] addSumProducts(List<productsDto1> products);
        Products deleteProduct(int CId);
        dynamic GetOrderProducts();
        dynamic GetOrderProductsDto();
        List<Products> GetProductsByCategory(int CId);
        dynamic GetProductsWithCategories();
        dynamic GetProductsWithCategoryDto();
    }
}