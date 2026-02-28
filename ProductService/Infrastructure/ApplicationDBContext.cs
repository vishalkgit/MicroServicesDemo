using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ProductService.Domain;

namespace ProductService.Infrastructure
{
    public class ApplicationDBContext:DbContext
    {
       
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options):base(options)
        {
            
        }

        public DbSet<Product> Products { get; set; }
    }
}
