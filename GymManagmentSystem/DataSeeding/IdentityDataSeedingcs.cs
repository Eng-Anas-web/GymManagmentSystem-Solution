using GymManagmentSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymManagmentSystem.DataSeeding
{
    public class IdentityDataSeedingcs
    {


        #region code Explanation
        /// IdentityDataSeeding
        /// => مسؤول عن إضافة بيانات أساسية للـ Identity داخل قاعدة البيانات
        /// عند تشغيل المشروع لأول مرة (Roles & Users).
        ///
        /// RoleManager<IdentityRole>
        /// => مسؤول عن إنشاء وإدارة الأدوار (Roles) زي SuperAdmin و Admin.
        ///
        /// UserManager<ApplicationsUser>
        /// => مسؤول عن إنشاء وإدارة المستخدمين (Users) وتعيين بياناتهم.
        ///
        /// roleManager.Roles.Any()
        /// => بيتأكد هل فيه Roles موجودة بالفعل، ولو مفيش بيتم إنشاؤها.
        ///
        /// userManager.Users.Any()
        /// => بيتأكد هل فيه Users موجودين بالفعل، ولو مفيش بيتم إنشاء المستخدمين.
        ///
        /// Password
        /// => هنبعت الـ Password كـ Plain Text عند استخدام CreateAsync
        /// والـ Identity هيعملها Hashing تلقائيًا قبل تخزينها في قاعدة البيانات
        /// عشان مينفعش نخزن كلمة المرور كنص صريح.
        ///
        /// ILogger
        /// => مسؤول عن تسجيل الأحداث والأخطاء (Logging).
        #endregion
        public static async Task SeedIdentityAsync(RoleManager<IdentityRole> roleManager , UserManager<ApplicationsUser> userManager  , ILogger logger)
        {
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!userManager.Users.Any())
            {
                var superAdmin = new ApplicationsUser
                {
                    FirstName = "Gym" , 
                    LastName = "Admin" , 
                    UserName  = "GymAdmin" , 
                    Email = "admin@gym.com" , 
                    PhoneNumber = "01019510963"
                };
                var admin = new ApplicationsUser
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "desk@gym.com",
                    PhoneNumber = "01009429363"
                };
                var admin02 = new ApplicationsUser
                {
                    FirstName = "Anas",
                    LastName = "Ebrahim",
                    UserName = "AnasEbrahim",
                    Email = "anas@gym.com",
                    PhoneNumber = "01000000000"
                };

                #region Code Expletion
                /// userManager.CreateAsync(user, password)
                /// => مسؤول عن إنشاء المستخدم وإضافته إلى قاعدة البيانات.
                /// بنمرر الـ Password كـ Plain Text، والـ Identity بيعمله Hashing تلقائيًا
                /// قبل تخزينه، عشان نحافظ على أمان كلمة المرور.
                ///
                /// result.Succeeded
                /// => بيتأكد هل عملية إنشاء المستخدم تمت بنجاح أم لا.
                ///
                /// userManager.AddToRoleAsync(user, roleName)
                /// => مسؤول عن ربط المستخدم بـ Role معين (تحديد صلاحياته).
                ///
                /// مثال:
                /// => superAdmin يتم إضافته إلى SuperAdmin Role.
                /// => admin يتم إضافته إلى Admin Role.
                ///
                /// Role-Based Authorization
                /// => نظام بيعتمد على الـ Roles لتحديد الصلاحيات المسموح بها لكل مستخدم.
                #endregion

                var result = await userManager.CreateAsync(superAdmin, "Anas123");
                if (result.Succeeded) await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                result = await userManager.CreateAsync(admin, "Anas123");
                if (result.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");

                result = await userManager.CreateAsync(admin02, "Anas123");
                if (result.Succeeded) await userManager.AddToRoleAsync(admin02, "Admin");

                logger.LogInformation("Seed Identity Users .........."); 
            }
            
        }
    }
}
