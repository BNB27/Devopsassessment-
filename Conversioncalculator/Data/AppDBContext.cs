using Microsoft.EntityFrameworkCore;
using Conversioncalculator.Models;
namespace Conversioncalculator.Data
{
 
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) { }
        public DbSet<Convertae> Convertlist { get; set; }
    }
}

