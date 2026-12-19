using GymManagmentSystem.Entities;
using GymManagmentSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymManagmentSystem.Context
{

    /// IdentityUser => عبارة عن Class جاهز من ASP.NET Core Identity
    /// مسؤول عن تخزين بيانات المستخدمين وإدارة الحسابات وتسجيل الدخول.
    /// بيحتوي على Properties جاهزة زي Email و UserName و PasswordHash و PhoneNumber.
    ///
    /// ApplicationsUser : IdentityUser
    /// => عملنا Class خاص بينا وورثنا من IdentityUser
    /// عشان نقدر نستخدم كل الخصائص الجاهزة ونضيف Properties جديدة
    /// تناسب مشروعنا، زي FirstName و LastName.
    ///
    /// IdentityDbContext<ApplicationsUser>
    /// => حددنا نوع الـ User اللي Identity هيستخدمه بدل IdentityUser الافتراضي.
    /// وبالتالي EF Core هيستخدم ApplicationsUser في جدول AspNetUsers
    /// ويضيف الأعمدة الجديدة FirstName و LastName بجانب الأعمدة الأصلية.
    ///
    /// base.OnModelCreating(modelBuilder)
    /// => تنفيذ إعدادات Identity الأساسية الخاصة بتكوين الجداول والعلاقات
    /// والـ Constraints قبل إضافة إعداداتنا الخاصة.
    public class GymDbContext:IdentityDbContext<ApplicationsUser>
    {

        public GymDbContext(DbContextOptions options) : base(options)
        { 
        
        
        
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;Database=GymDb; Trusted_Connection=true;TrustServerCertificate=true");
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); 
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        #region DBSet
        public DbSet<Trainer> Trainer { get; set; }
        public DbSet<Members> Members { get; set; }
        public DbSet<MemberShip> MemberShips { get; set; }
        public DbSet<Plain> Plains { get; set; }
        public DbSet<Session> Sessions { get; set; }
        #endregion
    }
}
