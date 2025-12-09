using CampusTicketSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusTicketSystem.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Create roles
            string[] roles = { "Admin", "Department", "Support", "Student", "Academic", "Staff" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create departments
            if (!context.Departments.Any())
            {
                var departments = new List<Department>
                {
                    new Department 
                    { 
                        Name = "Bilişim Teknolojileri", 
                        Description = "Bilişim ve yazılım sorunları için destek",
                        Email = "it@university.edu",
                        Phone = "+90 555 123 4567"
                    },
                    new Department 
                    { 
                        Name = "Kütüphane Hizmetleri", 
                        Description = "Kütüphane ve akademik kaynaklar desteği",
                        Email = "library@university.edu",
                        Phone = "+90 555 234 5678"
                    },
                    new Department 
                    { 
                        Name = "Öğrenci İşleri", 
                        Description = "Akademik ve idari işlemler desteği",
                        Email = "studentaffairs@university.edu",
                        Phone = "+90 555 345 6789"
                    },
                    new Department 
                    { 
                        Name = "İnsan Kaynakları", 
                        Description = "İnsan kaynakları ve personel yönetimi desteği",
                        Email = "hr@university.edu",
                        Phone = "+90 555 456 7890"
                    }
                };

                context.Departments.AddRange(departments);
                await context.SaveChangesAsync();
            }

            // Create admin user
            var adminUser = await userManager.FindByEmailAsync("admin@university.edu");
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin",
                    Email = "admin@university.edu",
                    FullName = "Sistem Yöneticisi",
                    Role = UserRole.Admin,
                    EmailConfirmed = true,
                    IsActive = true
                };

                await userManager.CreateAsync(adminUser, "Admin123!");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            // Create department managers
            var departments_list = context.Departments.ToList();
            var departmentRoles = new[] { "Bilişim Teknolojileri", "Kütüphane Hizmetleri", "Öğrenci İşleri", "İnsan Kaynakları" };
            
            for (int i = 0; i < departmentRoles.Length && i < departments_list.Count; i++)
            {
                var deptUser = await userManager.FindByEmailAsync($"dept{i+1}@university.edu");
                if (deptUser == null)
                {
                    deptUser = new ApplicationUser
                    {
                        UserName = $"dept{i+1}",
                        Email = $"dept{i+1}@university.edu",
                        FullName = $"{departmentRoles[i]} Müdürü",
                        Role = UserRole.Department,
                        DepartmentId = departments_list[i].Id,
                        EmailConfirmed = true,
                        IsActive = true
                    };

                    await userManager.CreateAsync(deptUser, "Dept123!");
                    await userManager.AddToRoleAsync(deptUser, "Department");
                }
            }

            // Create support users
            var supportUsers = new[] { "support1", "support2", "support3" };
            for (int i = 0; i < supportUsers.Length && i < departments_list.Count; i++)
            {
                var supportUser = await userManager.FindByEmailAsync($"{supportUsers[i]}@university.edu");
                if (supportUser == null)
                {
                    supportUser = new ApplicationUser
                    {
                        UserName = supportUsers[i],
                        Email = $"{supportUsers[i]}@university.edu",
                        FullName = $"Destek Personeli {i+1}",
                        Role = UserRole.Support,
                        DepartmentId = departments_list[i % departments_list.Count].Id,
                        EmailConfirmed = true,
                        IsActive = true
                    };

                    await userManager.CreateAsync(supportUser, "Support123!");
                    await userManager.AddToRoleAsync(supportUser, "Support");
                }
            }

            // Create student users
            var studentUsers = new[] { "student1", "student2", "student3" };
            for (int i = 0; i < studentUsers.Length; i++)
            {
                var student = await userManager.FindByEmailAsync($"{studentUsers[i]}@university.edu");
                if (student == null)
                {
                    student = new ApplicationUser
                    {
                        UserName = studentUsers[i],
                        Email = $"{studentUsers[i]}@university.edu",
                        FullName = $"Öğrenci {i+1}",
                        StudentNumber = $"2024{1000+i}",
                        Role = UserRole.Student,
                        EmailConfirmed = true,
                        IsActive = true
                    };

                    await userManager.CreateAsync(student, "Student123!");
                    await userManager.AddToRoleAsync(student, "Student");
                }
            }
        }
    }
}
