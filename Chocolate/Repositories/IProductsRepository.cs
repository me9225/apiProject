using Chocolate.DTO;
using Chocolate.Models;

namespace Chocolate.Repositories
{
    public interface IProductsRepository
    {
        Products[] addSumProducts(List<productsDto1> products);
        int CreateproductWithpro(productsDto1 prod);
        Products deleteProduct(int Id);
        List<Products> GetOrderProducts();
        List<productsDto> GetOrderProductsDtos();
        List<Products> GetProductsByCategory(int CId);
        dynamic GetProductsWithCategories();
        List<productsWithCategoryDto> GetProductsWithCategoryDto();
        bool tran();
    }
}