using LibMgmt.Models;
using Microsoft.EntityFrameworkCore;
namespace LibMgmt
{
    public class AppDBContext: DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options):base(options)
        { }

        public DbSet<Book> Books { get; set; }

    }
}
