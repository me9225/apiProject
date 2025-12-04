using Chocolate.DTO;
using Chocolate.Models;
using Chocolate.Repositories;

namespace Chocolate.Services
{
    public class ProductService : IProductService
    {
        private readonly ProductsRepository _repository = new();


        public dynamic GetProductsWithCategories()
        {
            return _repository.GetProductsWithCategories();
        }
        public dynamic GetOrderProducts()
        {
            return _repository.GetOrderProducts();
        }
        public List<Products> GetProductsByCategory(int CId)
        {
            return _repository.GetProductsByCategory(CId);
        }

        public Products deleteProduct(int CId)
        {
            return _repository.deleteProduct(CId);
        }
        //public productsDto deleteProductDto(int CId)
        //{
        //    return _repository.deleteProductDto(CId);
        //}


        public Products[] addSumProducts(List<productsDto1> products)
        {
            return _repository.addSumProducts(products);
        }

        public dynamic GetOrderProductsDto()
        {
            return _repository.GetOrderProductsDtos();
        }

        public dynamic GetProductsWithCategoryDto()
        {
            return _repository.GetProductsWithCategoryDto();
        }
        //public dynamic productsWithSubCategories()
        //{
        //    return _repository.productsWithSubCategories();
        //}

        //public Book CreateBook(Book book)
        //{
        //    return _repository.CreateBook(book);
        //}
    }
}
