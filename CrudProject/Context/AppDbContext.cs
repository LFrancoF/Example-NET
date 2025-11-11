using CrudProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudProject.Context
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
            
        }

        public DbSet<Categoria> Categories { get; set; }
        public DbSet<Producto> Productos { get; set; }
    }
}
