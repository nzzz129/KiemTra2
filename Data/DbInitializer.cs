using Microsoft.AspNetCore.Identity;
using PCM.Web.Models;
using PCM.Web.Data;

namespace PCM.Web.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            context.Database.EnsureCreated();

            // Create Admin Role
            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            // Create Admin User
            var adminEmail = "admin@pcm.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "Hệ thống Admin",
                    EmailConfirmed = true,
                    DuprRank = 5.0
                };
                await userManager.CreateAsync(adminUser, "Admin123");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // Seed Categories
            if (!context.Categories.Any())
            {
                context.Categories.AddRange(
                    new Category { Name = "Tiền sửa đèn", Type = CategoryType.Expense },
                    new Category { Name = "Tiền tất niên", Type = CategoryType.Expense },
                    new Category { Name = "Đóng quỹ tháng", Type = CategoryType.Income },
                    new Category { Name = "Tài trợ giải đấu", Type = CategoryType.Income }
                );
            }

            // Seed Courts
            if (!context.Courts.Any())
            {
                context.Courts.AddRange(
                    new Court { Name = "Sân 1", Description = "Sân trong nhà, mặt thảm" },
                    new Court { Name = "Sân 2", Description = "Sân ngoài trời, có mái che" },
                    new Court { Name = "Sân 3", Description = "Sân thi đấu chuẩn quốc tế" }
                );
            }

            // Seed News
            if (!context.News.Any())
            {
                var admin = await userManager.FindByEmailAsync(adminEmail);
                context.News.Add(new News
                {
                    Title = "Chào mừng đến với Vợt Thủ Phố Núi!",
                    Content = "Chúc mừng hệ thống quản lý CLB đã chính thức đi vào hoạt động. Chúc anh em Vui - Khỏe - Có Thưởng!",
                    IsPinned = true,
                    CreatedDate = DateTime.Now,
                    AuthorId = admin?.Id
                });
            }

            await context.SaveChangesAsync();
        }
    }
}
