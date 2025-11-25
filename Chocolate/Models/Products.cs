
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Chocolate.Models
{
    public class Products
    {
        public int Id { get; set; }
        [MaxLength(30)]
        [Required]
        public String? Name { get; set; }=string.Empty;
        public String? Description { get; set; } = string.Empty;
        public int? Cost { get; set; }
        public Categories? Category { get; set; }
        public int? CategoryId { get; set; }
        public bool? isDeleted { get; set; }
        public ICollection<Orders>? orderList { get; set; } = new List<Orders>();

    }
}
