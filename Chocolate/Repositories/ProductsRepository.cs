using Chocolate.Data;
using Chocolate.DTO;
using Chocolate.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Net;

namespace Chocolate.Repositories
{

    public class ProductsRepository
    {
        ShopContext context = ShopContextFactory.CreateContext();
        public List<productsWithCategoryDto> GetProductsWithCategoryDto()
        {
            var products = context.Products
                            .Where(p => p.isDeleted != true)
                            .Select(p => new productsWithCategoryDto
                            {
                                Name = p.Name,
                                Category = p.Category.Name
                            }).ToList();
            return products;

        }
        public dynamic GetProductsWithCategories()
        {
            var products = context.Products
                            .Where(p => p.isDeleted != true)
                            .Select(a => new
                            {
                                a.Name,
                                c = a.Category.Name,
                            })

                            .ToList();
            return products;
        }

        public List<productsDto> GetOrderProductsDtos()
        {
            var products = context.Products
                    .Where(p => p.isDeleted != true)
                    .Select(b => new productsDto
                    {
                        Name = b.Name,
                        Description = b.Description,
                        Cost = b.Cost,
                    })
                    .OrderBy(p => p.Name)
                    .ToList();
            return products;
        }
        public List<Products> GetOrderProducts()
        {
            var products = context.Products
                            .Where(p => p.isDeleted != true)
                            .OrderBy(a => a.Name)
                            .ToList();
            return products;
        }
        public List<Products> GetProductsByCategory(int CId)
        {
            var products = context.Products
                            .Where(c => c.Category.Id == CId && c.isDeleted != true)
                            .ToList();
            return products;
        }
        //public productsDto deleteProductDto(int Id)
        //{
        //    var product = context.Products
        //                    .Where(p => p.Id == Id)
        //                    .Select(p=>new productsDto
        //                    {
        //                         Name=p.Name,
        //                         Description=p.Description,
        //                         Cost=p.Cost,
        //                         isDeleted=p.isDeleted
        //                    })
        //                    .ToList();
        //    product[0].isDeleted = true;
        //    context.Update(product[0]);
        //    return product[0];
        //}
        public Products deleteProduct(int Id)
        {
            var product = context.Products
                            .Where(p => p.Id == Id)
                            .ToList();
            product[0].isDeleted = true;
            context.Update(product[0]);
            return product[0];
        }

        public Products[] addSumProducts(List<productsDto1> products)
        {
            Products[] p=new Products[products.Count];
            for (int i = 0; i < p.Length; i++)  
            {
                p[i]=new Products();
                p[i].Name = products[i].Name;
                p[i].Description = products[i].Description;
                p[i].Cost = products[i].Cost;
                p[i].isDeleted= products[i].isDeleted;
                p[i].CategoryId = products[i].CategoryId;
                
            }
            context.Products.AddRange(p);
            context.SaveChanges();
            
            
            return p;
        }
        //public List<productsWithSubCategories> productsWithSubCategories()
        //{
        //    var products = context.Products
        //           .Where(p => p.isDeleted != true)
        //           .Select(b => new productsWithSubCategories
        //           {
        //               Name = b.Name,
        //               Category = b.Category.Name,
        //               SubCategories = b.Category.SubCategories,
        //           })
        //           .OrderBy(p => p.Name)
        //           .ToList();
        //    return products;
        //}

        public int CreateproductWithpro(productsDto1 prod)
        {
            var output = new SqlParameter
            {
                ParameterName = "@newproduct",
                SqlDbType = System.Data.SqlDbType.Int,
                Direction = System.Data.ParameterDirection.Output
            };

            var param = new[]
            {
                output,
                new SqlParameter("@Name",prod.Name),
                new SqlParameter("@Description",prod.Description),
                new SqlParameter("@Cost",prod.Cost),
                new SqlParameter("@CategoryId",prod.CategoryId),
                new SqlParameter("@isDeleted",prod.isDeleted)
            };

            context.Database.ExecuteSqlRaw(
                "exec addProductPro  @newproduct OUTPUT,@Name,@Description,@Cost,@CategoryId,@isDeleted",
                param
                );
            int newProdId = (int)output.Value;
            return newProdId;
        }

        public bool tran()
        {
            using var transaction = context.Database.BeginTransaction();
            try
            {

                var output = new SqlParameter
                {
                    ParameterName = "@newproduct",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Output
                };

                var param = new[]
                {
                output,
                new SqlParameter("@Name", "שוקו"),
                new SqlParameter("@Description", "שוקולד"),
                new SqlParameter("@Cost", 2),
                new SqlParameter("@CategoryId", 2),
                new SqlParameter("@isDeleted", false)
            };
                // First procedure
                context.Database.ExecuteSqlRaw("exec addProductPro  @newproduct OUTPUT,@Name,@Description,@Cost,@CategoryId,@isDeleted",
                param);
                // Second procedure
                var output2 = new SqlParameter
                {
                    ParameterName = "@newproduct",
                    SqlDbType = System.Data.SqlDbType.Int,
                    Direction = System.Data.ParameterDirection.Output
                };

                var param2 = new[]
                {
                output,
                new SqlParameter("@Name", "2שוקו"),
                 new SqlParameter("@Description", "2שוקולד"),
                 new SqlParameter("@Cost", 22),
                 new SqlParameter("@CategoryId", 1),
                 new SqlParameter("@isDeleted", false)
            };
               
                context.Database.ExecuteSqlRaw("exec addProductPro  @newproduct OUTPUT,@Name,@Description,@Cost,@CategoryId,@isDeleted",
                param2);
                
                transaction.Commit();
                return true;
                
            }
            catch

            {

                transaction.Rollback();
                throw;

            }
        }
    }                                            
}                                                  
