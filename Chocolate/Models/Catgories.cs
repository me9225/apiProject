using System.ComponentModel.DataAnnotations;

namespace Chocolate.Models
{
    public class Categories
    {
       
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        [MinLength(3)]
        public String Name { get; set; } = string.Empty;
        public List<Products> products { get; set; }
        //public List<SubCategories> SubCategories { get; set; }=new List<SubCategories>();

    }
}

