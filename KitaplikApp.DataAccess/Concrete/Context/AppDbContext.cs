using KitaplikApp.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace KitaplikApp.DataAccess.Concrete.Context
{
    public class AppDbContext:DbContext
    {
        public AppDbContext()
        {
            
        }
        public DbSet<Book> Books { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=appBooks.db");
        }
    }
}