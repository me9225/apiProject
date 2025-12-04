using Chocolate.Models;
using Chocolate.Repositories;
using Chocolate.Services;
using Chocolate.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

namespace Chocolate.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController:ControllerBase
    {
        private readonly IProductService _productService ;
        private readonly IProductsRepository _productRepository;

        public ProductsController(IProductService productService, IProductsRepository productRepository)
        {
            _productService = productService;
            _productRepository = productRepository;
        }

        public List<Products> productsList = new List<Products>()
        {
            new Products (){ Id = 1,Name="שוקולד בלגי",Cost=17 },
             new Products (){ Id = 2,Name="שוקולד שוויצרי",Cost=20 }
        };

        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(productsList);
        }

        [HttpPost]
        public IActionResult CreateProduct([FromBody] Products prod)
        {
            try
            {
                productsList.Add(prod);
                
                    return Ok(productsList);
              
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);


            }

        }


        [HttpGet("{id}")]
        public IActionResult getProductById(int id)
        {
            Products? prod=productsList.Find(x => x.Id == id);
            if(prod != null)
                return Ok(prod);
            else return BadRequest("not found");
        }

        [HttpPut]
        public IActionResult UpdateProduct([FromBody] Products prod)
        {
            Products? prod2 = productsList.Find(x => x.Id == prod.Id);
            if (prod2 != null)
            {
                prod2.Id = prod.Id;
                prod2.Name = prod.Name;
                prod2.Cost = prod.Cost;
                prod2.Description = prod.Description;
                prod2.Category = prod.Category;
  
                return Ok(productsList);
            }
            else return BadRequest("not found");

        }

        [HttpGet]
        [Route("pagination")]
        public IActionResult GetPagination([FromQuery] int page = 1, [FromQuery] int size = 2)
        {
            var pageData = productsList.
                Skip((page - 1) * size)
                .Take(size)
                .ToList();
            return Ok(pageData);
        }
        [HttpGet]
        [Route("GetProductsWithCategoryDto")]
        public IActionResult GetProductsWithCategoryDto()
        {
            return Ok(_productService.GetProductsWithCategoryDto());
        }

        [HttpGet]
        [Route("getCategories")]
        public IActionResult GetProductsWithCategories()
        {
            return Ok(_productService.GetProductsWithCategories());
        }
        [HttpGet]
       
        [Route("getOrderProductsDto")]
        public IActionResult GetOrderProducts()
        {
            return Ok(_productService.GetOrderProductsDto());
        }
        [HttpGet]

        [Route("GetProductsByCategory")]
        public IActionResult GetProductsByCategory(int CId)
        {
            return Ok(_productService.GetProductsByCategory(CId));
        }
       
        [HttpPut]

        [Route("deleteProduct")]
        public IActionResult deleteProduct(int CId)
        {
            return Ok(_productService.deleteProduct(CId));
        }

        [HttpPost]
        
        [Route("addSumProducts")]
        public IActionResult addSumProducts(List<productsDto1> products)
        {
            return Ok(_productService.addSumProducts(products));
        }
        //[HttpGet]

        //[Route("productsWithSubCategories")]
        //public IActionResult productsWithSubCategories()
        //{
        //    return Ok(_productService.productsWithSubCategories());
        //}
        [HttpPost]
        [Route("CreateproductWithpro")]
        public IActionResult CreateproductWithpro([FromBody] productsDto1 prod)
        {
            try
            {
                int res = _productRepository.CreateproductWithpro(prod);
                return Ok(res);
            }
            catch (Exception ex)
            {
                Console.WriteLine("failed CreateBook", ex);
                return BadRequest("user not create");
            }
        }
        [HttpPost]
        [Route("tran")]
        public IActionResult tran()
        {
            try
            {
               
                return Ok( _productRepository.tran());
            }
            catch (Exception ex)
            {
                Console.WriteLine("failed CreateBook", ex);
                return BadRequest("user not create");
            }
        }

    }
}
