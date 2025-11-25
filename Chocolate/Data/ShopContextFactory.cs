using Microsoft.EntityFrameworkCore;

namespace Chocolate.Data
{
    public class ShopContextFactory
    {
        private const string ConnectionString = "Server=srv2\\pupils;DataBase=ShopDemo0583239225;Integrated Security=SSPI;" +
            "Persist Security Info=False;TrustServerCertificate=true";

        public static ShopContext CreateContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<ShopContext>();
            optionsBuilder.UseSqlServer(ConnectionString);
            return new ShopContext (optionsBuilder.Options);
        }
    }
}
