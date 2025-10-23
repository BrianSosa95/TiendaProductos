using System.Data.Entity;
using TiendaProductos.Models;

namespace TiendaProductos.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor: usa la cadena DefaultConnection del Web.config
        public ApplicationDbContext() : base("DefaultConnection") { }

        public DbSet<Product> Products { get; set; }
    }
}
