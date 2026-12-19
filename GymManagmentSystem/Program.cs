using GymManagmentSystem.Context;
using GymManagmentSystem.Entities.Identity;
using GymManagmentSystem.MailHelper;
using GymManagmentSystem.Profiles;
using GymManagmentSystem.Repositories.Classes;
using GymManagmentSystem.Repositories.InterFaces;
using GymManagmentSystem.Services.Classces;
using GymManagmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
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
            builder.Services.AddScoped<IAnlayticsService, AnlayticsService>();
            builder.Services.AddScoped<IMailService , MailService>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            #region Identity
            #region Code Explanation

            /// AddIdentity<ApplicationsUser, IdentityRole>()
            /// => تسجيل نظام ASP.NET Core Identity داخل التطبيق.
            /// ApplicationsUser: نوع المستخدم المخصص الذي أنشأناه.
            /// IdentityRole: النوع المسؤول عن إدارة الأدوار (Roles).

            /// option.User.RequireUniqueEmail = true
            /// => التأكد من أن كل مستخدم يكون له Email مختلف عن باقي المستخدمين.

            /// option.Password.RequiredLength = 6
            /// => تحديد أقل طول مسموح به لكلمة المرور وهو 6 أحرف.

            /// option.Lockout.MaxFailedAccessAttempts = 5
            /// => تحديد الحد الأقصى لمحاولات تسجيل الدخول الفاشلة قبل تطبيق الحظر.
            /// ملاحظة: يجب تفعيل Lockout في عملية تسجيل الدخول حتى يعمل الحظر.

            /// option.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5)
            /// => تحديد مدة الحظر الافتراضية بخمس دقائق.

            /// AddEntityFrameworkStores<GymDbContext>()
            /// => تحديد أن Identity سيستخدم Entity Framework Core للتعامل مع قاعدة البيانات.
            /// وتُخزَّن بيانات المستخدمين والأدوار داخل قاعدة البيانات المرتبطة بـ GymDbContext.

            /// AddDefaultTokenProviders()
            /// => تسجيل مزودي إنشاء والتحقق من الـ Tokens الافتراضية الخاصة بـ Identity.
            /// تُستخدم في عمليات مثل:
            /// 1. تأكيد البريد الإلكتروني (Email Confirmation).
            /// 2. إعادة تعيين كلمة المرور (Password Reset).
            /// 3. تغيير البريد الإلكتروني والتحقق منه.
            /// 4. التحقق من بعض العمليات الحساسة.

            #endregion

            builder.Services.AddIdentity<ApplicationsUser, IdentityRole>(option =>
            {
                option.User.RequireUniqueEmail = true;
                option.Password.RequireNonAlphanumeric = false;
                option.Password.RequiredLength = 6;
                option.Lockout.MaxFailedAccessAttempts = 5;
                option.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            }).AddEntityFrameworkStores<GymDbContext>().AddDefaultTokenProviders();
            #endregion

            builder.Services.Configure<DataProtectionTokenProviderOptions>(options => options.TokenLifespan = TimeSpan.FromHours(2));
            builder.Services.ConfigureApplicationCookie(option =>
            {
                option.LoginPath = "/Account/Login";
                option.AccessDeniedPath = "/Account/AccessDenied";
            });

            ////Read setting???
            builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));        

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

            app.UseAuthentication();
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
