using BLL.BLL;
using BLL.Interfaces;
using DA;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Presentaion
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSession();


            builder.Services.AddScoped<IInstructorBL,InstructorBL>();
            builder.Services.AddScoped<IDepartmentBL, DepartmentBL>();
            builder.Services.AddScoped<ICourseBL, CourseBL>();
            builder.Services.AddScoped<ITraineeBL, TraineeBL>();


            builder.Services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("CS"));

            });
           
            
            
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();


            app.UseSession();
            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Instructor}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
