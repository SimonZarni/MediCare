using Microsoft.AspNetCore.Identity;

namespace MediCare.Data
{
    public static class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            // Get required services
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

            // Define role names
            string[] roleNames = { "Admin", "Doctor", "Patient" };

            // Create roles if they don't exist
            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    // Create the roles and seed them to the database
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // --- Create a default Admin user ---
            var adminEmail = "admin@medicare.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            // If the admin user doesn't exist, create it
            if (adminUser == null)
            {
                var newAdminUser = new IdentityUser()
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true, // Set to true to bypass email confirmation
                };

                // Create the user with a password
                var createResult = await userManager.CreateAsync(newAdminUser, "Admin@123");

                // If user creation is successful, assign the 'Admin' role
                if (createResult.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdminUser, "Admin");
                }
            }
        }
    }
}