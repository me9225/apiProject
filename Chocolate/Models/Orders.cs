namespace Chocolate.Models
{
    public class Orders
    {
        public int? Id { get; set; }
        public int? userId { get; set; }
        public Users? user { get; set; }
        public ICollection<Products>? produtsList { get; set; }=new List<Products>();
    }
}
