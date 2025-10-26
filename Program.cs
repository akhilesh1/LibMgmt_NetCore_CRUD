using LibMgmt.Service;
using Microsoft.EntityFrameworkCore;

namespace LibMgmt
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddDbContext<AppDBContext>(o => o.UseInMemoryDatabase("BooksDB"));

            builder.Services.AddScoped<IBookRepository,BookRepository>();
            builder.Services.AddScoped<BookService>();
            builder.Services.AddControllersWithViews();

            var app = builder.Build();
            
            if (!app.Environment.IsDevelopment())
            {
                app.UseHttpsRedirection();
            }
            
            app.UseStaticFiles();
            app.UseRouting();
            //app.UseAuthorization();
            
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Book}/{action=Index}/{id?}");
            
            app.Run();
        }
    }
}
