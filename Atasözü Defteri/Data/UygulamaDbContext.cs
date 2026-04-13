using AtasozuDefteri.Models;
using Microsoft.EntityFrameworkCore;
namespace AtasozuDefteri.Data
{
    public class UygulamaDbContext : DbContext
    {
        public UygulamaDbContext(DbContextOptions<UygulamaDbContext> options) :
        base(options)
        {
        }
        public DbSet<Atasozu> Atasozleri { get; set; }
    }
}