using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Eventify.Models;

namespace Eventify.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Ensure database is created
        await context.Database.EnsureCreatedAsync();

        // Create roles
        string[] roles = { "Admin", "Student" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // Create admin user
        const string adminEmail = "admin@eventify.com";
        const string adminPassword = "Admin123!";
        
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                Name = "Admin User",
                Program = "Administration",
                Year = "N/A"
            };

            var result = await userManager.CreateAsync(adminUser, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // Create sample student users
        var students = new[]
        {
            new { Email = "student1@eventify.com", Password = "Student123!", Name = "John Doe", Program = "Computer Science", Year = "2024" },
            new { Email = "student2@eventify.com", Password = "Student123!", Name = "Jane Smith", Program = "Business", Year = "2025" },
            new { Email = "student3@eventify.com", Password = "Student123!", Name = "Bob Johnson", Program = "Engineering", Year = "2023" }
        };

        foreach (var student in students)
        {
            if (await userManager.FindByEmailAsync(student.Email) == null)
            {
                var studentUser = new ApplicationUser
                {
                    UserName = student.Email,
                    Email = student.Email,
                    EmailConfirmed = true,
                    Name = student.Name,
                    Program = student.Program,
                    Year = student.Year
                };

                var result = await userManager.CreateAsync(studentUser, student.Password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(studentUser, "Student");
                }
            }
        }

        // Create sample events if none exist
        if (!await context.Events.AnyAsync())
        {
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser != null)
            {
                var events = new[]
                {
                    new Event
                    {
                        Title = "Welcome Back Social",
                        Description = "Join us for a fun social event to kick off the semester!",
                        Date = DateTime.Today.AddDays(7),
                        StartTime = new TimeSpan(18, 0, 0),
                        EndTime = new TimeSpan(21, 0, 0),
                        Location = "Student Center",
                        Capacity = 50,
                        Status = "Active",
                        Tags = "social, welcome",
                        CreatedByUserId = adminUser.Id
                    },
                    new Event
                    {
                        Title = "Tech Workshop: Introduction to ASP.NET",
                        Description = "Learn the basics of ASP.NET Core MVC development.",
                        Date = DateTime.Today.AddDays(14),
                        StartTime = new TimeSpan(10, 0, 0),
                        EndTime = new TimeSpan(12, 0, 0),
                        Location = "Computer Lab 101",
                        Capacity = 30,
                        Status = "Active",
                        Tags = "workshop, technical, programming",
                        CreatedByUserId = adminUser.Id
                    },
                    new Event
                    {
                        Title = "Career Fair 2025",
                        Description = "Meet with potential employers and explore career opportunities.",
                        Date = DateTime.Today.AddDays(21),
                        StartTime = new TimeSpan(9, 0, 0),
                        EndTime = new TimeSpan(16, 0, 0),
                        Location = "Main Gymnasium",
                        Capacity = 200,
                        Status = "Active",
                        Tags = "career, networking",
                        CreatedByUserId = adminUser.Id
                    },
                    new Event
                    {
                        Title = "Study Group Session",
                        Description = "Collaborative study session for upcoming exams.",
                        Date = DateTime.Today.AddDays(10),
                        StartTime = new TimeSpan(14, 0, 0),
                        EndTime = new TimeSpan(16, 0, 0),
                        Location = "Library Study Room",
                        Capacity = 15,
                        Status = "Active",
                        Tags = "academic, study",
                        CreatedByUserId = adminUser.Id
                    }
                };

                foreach (var evt in events)
                {
                    evt.RemainingSeats = evt.Capacity;
                    context.Events.Add(evt);
                }

                await context.SaveChangesAsync();
            }
        }
    }
}

