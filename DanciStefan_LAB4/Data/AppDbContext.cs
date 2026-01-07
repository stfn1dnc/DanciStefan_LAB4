using DanciStefan_LAB4.Models;
using Microsoft.EntityFrameworkCore;
using DanciStefan_LAB4.Models;
namespace DanciStefan_LAB4.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
        {
        }
        public DbSet<PredictionHistory> PredictionHistories { get; set; }
    }
}
