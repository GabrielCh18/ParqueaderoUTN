using Microsoft.EntityFrameworkCore;
using ParqueaderoUTN.Models;
namespace ParqueaderoUTN.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<RegistroParqueo> RegistrosParqueo { get; set; }
    }
}
