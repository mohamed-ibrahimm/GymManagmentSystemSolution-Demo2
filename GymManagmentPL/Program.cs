using GymManagmentBLL;
using GymManagmentBLL.Services.Classes;
using GymManagmentBLL.Services.Interfaces;
using GymManagmentDAL.Data.Context;
using GymManagmentDAL.Data.DataSeed;
using GymManagmentDAL.Reposotories.Classes;
using GymManagmentDAL.Reposotories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Core.Services;
using Umbraco.Core.Services.Implement;

namespace GymManagmentPL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<GymDBContext>(option =>
            {
                option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                //option.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnection"]);
                //option.UseSqlServer(builder.Configuration["ConnectionStrings:DefaultConnection"]);
			});
            //builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            //builder.Services.AddScoped<IPaneReository, PlaneRepository>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<ISessionREpository, SessionRepository>();
            builder.Services.AddAutoMapper(x => x.AddProfile(new MappingProfile()));
            builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
            builder.Services.AddScoped<GymManagmentBLL.Services.Interfaces.IMemberService , GymManagmentBLL.Services.Classes.MemberService>();
            builder.Services.AddScoped<GymManagmentBLL.Services.Interfaces.ITrainerService, GymManagmentBLL.Services.Classes.TrainerService>();
            builder.Services.AddScoped<GymManagmentBLL.Services.Interfaces.IPlaneService, GymManagmentBLL.Services.Classes.PlanService>();
            builder.Services.AddScoped<GymManagmentBLL.Services.Interfaces.ISessionService, GymManagmentBLL.Services.Classes.SessionService>();


            var app = builder.Build();
            #region Data Seeding
            using var scope= app.Services.CreateScope();
            var dbcontex= scope.ServiceProvider.GetRequiredService<GymDBContext>();
            var pendingMigration= dbcontex.Database.GetPendingMigrations();
            if (pendingMigration?.Any() ?? false)
			{
				dbcontex.Database.Migrate();
			}
			GymContextSeeding.SeedData(dbcontex, app.Environment.ContentRootPath);
			#endregion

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

            app.MapStaticAssets();
           
       
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id:?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
