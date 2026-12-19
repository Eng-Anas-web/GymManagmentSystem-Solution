
using GymManagmentSystem.Context;
using GymManagmentSystem.DataSeeding;
using GymManagmentSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace GymManagmentSystem
{
    public static class ProgramExtention
    {
        #region Code Explanation

        /// ProgramExtention
        /// => Static Class بنحط فيها Extension Methods خاصة بالـ Program.

        /// MigrationAndSeedAsync
        /// => Extension Method خاصة بـ WebApplication.
        /// بنستخدمها لتنفيذ الـ Migrations وإضافة البيانات الأساسية للـ Database.

        /// this WebApplication app
        /// => كلمة this بتحول الـ Method إلى Extension Method.
        /// وبالتالي نقدر نستدعيها مباشرة من كائن WebApplication.

        /// app.Services.CreateScope()
        /// => إنشاء Scope جديد للحصول على الخدمات المسجلة في Dependency Injection.
        /// بنحتاجه عشان نقدر نستخدم الـ Scoped Services خارج الـ HTTP Request.

        /// using var scope
        /// => إنشاء Scope يتم التخلص منه تلقائيًا عند انتهاء استخدامه.

        /// scope.ServiceProvider.GetRequiredService<T>()
        /// => الحصول على Service مسجلة في Dependency Injection.
        /// ولو الخدمة مش مسجلة بيحصل Exception.

        /// GymDbContext
        /// => الوصول إلى الـ Database من خلال EF Core.

        /// ILogger<Program>
        /// => مسؤول عن تسجيل المعلومات والأحداث والأخطاء (Logging).

        /// GetPendingMigrationsAsync()
        /// => جلب الـ Migrations التي لم يتم تطبيقها على قاعدة البيانات بعد.

        /// ToList()
        /// => تحويل النتيجة إلى List حتى نقدر نستخدم Count.

        /// pending.Count > 0
        /// => التأكد هل فيه Migrations معلقة لم يتم تطبيقها.

        /// LogInformation()
        /// => تسجيل رسالة Information في الـ Logs.
        /// {count} مكان يتم استبداله بعدد الـ Migrations المعلقة.

        /// Database.MigrateAsync()
        /// => تطبيق الـ Migrations المعلقة وتحديث شكل قاعدة البيانات.

        /// app.Environment.ContentRootPath
        /// => الحصول على المسار الأساسي للمشروع (Root Directory).

        /// Path.Combine()
        /// => دمج أجزاء المسار بطريقة صحيحة حسب نظام التشغيل.

        /// wwwroot/Files
        /// => تحديد مكان ملفات البيانات المستخدمة في عملية Seeding.

        /// GymDataSeeding.SeedAsync()
        /// => إضافة البيانات الأساسية الخاصة بالمشروع إلى قاعدة البيانات.

        /// RoleManager<IdentityRole>
        /// => مسؤول عن إنشاء وإدارة الـ Roles مثل Admin و SuperAdmin.

        /// UserManager<IdentityUser>
        /// => مسؤول عن إنشاء وإدارة المستخدمين في Identity.
        /// ملاحظة: بما أن المستخدم عندك ApplicationsUser،
        /// المفروض تستخدم UserManager<ApplicationsUser>.

        /// IdentityDataSeedingcs.SeedIdentityAsync()
        /// => إضافة المستخدمين والأدوار الأساسية إلى Identity Database.

        #endregion

        public static async Task MigrationAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();

            if (pending.Count > 0)
            {
                logger.LogInformation("Applying {count} Pending migration....", pending.Count);
                await dbContext.Database.MigrateAsync();
            }

            var seedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsync(dbContext, seedPath, logger);

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationsUser>>();

            await IdentityDataSeedingcs.SeedIdentityAsync(roleManager, userManager, logger);
        }
    }
}
