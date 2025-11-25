using Chocolate.Models;

namespace Chocolate.DTO
{
    public class productsDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int? Cost { get; set; }
        public bool? isDeleted { get; set; }

    }
    public class productsWithCategoryDto
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public bool? isDeleted { get; set; }


    }
    public class productsWithSubCategories
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public List<SubCategories> SubCategories { get; set; }=new List<SubCategories>();
        public bool? isDeleted { get; set; }


    }
    public class productsDto1
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int? Cost { get; set; }
        public int? CategoryId { get; set; }
        public bool? isDeleted { get; set; }
      

    }
}
