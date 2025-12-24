using Microsoft.AspNetCore.Identity;

namespace HotelManagementSystem.Data;

public static class SeedData
{
    public static async Task EnsureSeeded(IServiceProvider serviceProvider)
    {
        // Ensure database is created (useful when migrations tool is not available)
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();

        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        var adminRole = "Admin";
        var frontDeskRole = "FrontDesk";
        // Seed roles
        if (!await roleManager.RoleExistsAsync(adminRole))
            await roleManager.CreateAsync(new IdentityRole(adminRole));
        if (!await roleManager.RoleExistsAsync(frontDeskRole))
            await roleManager.CreateAsync(new IdentityRole(frontDeskRole));

        // Seed admin user
        var adminUserName = "admin";
        var adminEmail = "admin@hotel.local";
        var adminUser = await userManager.FindByNameAsync(adminUserName);
        if (adminUser == null)
        {
            adminUser = new IdentityUser { UserName = adminUserName, Email = adminEmail, EmailConfirmed = true };
            var result = await userManager.CreateAsync(adminUser, "1234");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(adminUser, adminRole);
        }

        // Seed frontdesk user
        var fdUserName = "frontdesk";
        var fdEmail = "frontdesk@hotel.local";
        var fdUser = await userManager.FindByNameAsync(fdUserName);
        if (fdUser == null)
        {
            fdUser = new IdentityUser { UserName = fdUserName, Email = fdEmail, EmailConfirmed = true };
            var result = await userManager.CreateAsync(fdUser, "1234");
            if (result.Succeeded)
                await userManager.AddToRoleAsync(fdUser, frontDeskRole);
        }
    }
}