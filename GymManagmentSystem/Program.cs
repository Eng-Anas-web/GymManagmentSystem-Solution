using GymManagmentSystem.Context;
using GymManagmentSystem.Profiles;
using GymManagmentSystem.Repositories.Classes;
using GymManagmentSystem.Repositories.InterFaces;
using GymManagmentSystem.Services.Classces;
using GymManagmentSystem.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Security.Policy;

namespace GymManagmentSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<GymDbContext>(options =>
            {
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                );
            });

            builder.Services.AddScoped<IPlanRepository, PlanRepositories>();
            builder.Services.AddScoped<IMemberShips , MemberShipRepository>();
            builder.Services.AddScoped<IPlainService, PlainService>();
            builder.Services.AddScoped<IMemberShipsRepository, MemberShipsRepository>();
            builder.Services.AddScoped<IMemberShipsService , MemberShipsService>();
            builder.Services.AddScoped<ITrainerRepository, TrainerRepository>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();
            builder.Services.AddScoped<ISessionRepo , SessionRepo>();
            builder.Services.AddScoped<IMemberShipService, MemberShipService>();
            builder.Services.AddScoped<ISessionService, SessionService>();
            builder.Services.AddScoped<IAttahmentService, AtthementService>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddAutoMapper(opt =>
            {
                opt.AddProfile(new MappingProfile());
            });
            var app = builder.Build();

            await app.MigrationAndSeedAsync();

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
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
