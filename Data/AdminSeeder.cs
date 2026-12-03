using KayesAhmed_Lab2.Models;
using Microsoft.AspNetCore.Identity;

namespace KayesAhmed_Lab2.Data
{
    public static class AdminSeeder
    {
        public static async Task SeedAsync(
            IServiceProvider services,
            IConfiguration configuration)
        {
            var roleManager =
                services.GetRequiredService<RoleManager<IdentityRole>>();

            var userManager =
                services.GetRequiredService<UserManager<ApplicationUser>>();

            const string roleName = "Administrator";

            // STEP 1: Create the Administrator role.
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                var roleResult = await roleManager.CreateAsync(
                    new IdentityRole(roleName));

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        string.Join("; ",
                            roleResult.Errors.Select(e => e.Description)));
                }
            }

            // STEP 2: Read credentials from configuration.
            var email = configuration["AdminSeed:Email"]?.Trim();
            var password = configuration["AdminSeed:Password"];

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine(
                    "ADMIN CHECK: Email or password configuration is missing.");

                return;
            }

            // STEP 3: Check whether the administrator exists.
            var user = await userManager.FindByEmailAsync(email);

            Console.WriteLine(
                user == null
                    ? "ADMIN CHECK: Account NOT FOUND"
                    : "ADMIN CHECK: Account EXISTS");

            // STEP 4: Create an administrator if necessary.
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = "QuTech Administrator",
                    EmailConfirmed = true,
                    Role = roleName
                };

                var createResult = await userManager.CreateAsync(
                    user,
                    password);

                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Administrator creation failed: " +
                        string.Join("; ",
                            createResult.Errors.Select(e => e.Description)));
                }

                Console.WriteLine(
                    "ADMIN CHECK: Administrator account created successfully.");
            }
            else
            {
                // STEP 5: Optional one-time password reset.
                // Only enabled in Development when explicitly requested.
                var environment =
                    services.GetRequiredService<IHostEnvironment>();

                bool resetRequested =
                    configuration["AdminSeed:ResetPassword"] == "true";

                if (environment.IsDevelopment() && resetRequested)
                {
                    var resetToken =
                        await userManager.GeneratePasswordResetTokenAsync(user);

                    var resetResult =
                        await userManager.ResetPasswordAsync(
                            user,
                            resetToken,
                            password);

                    if (!resetResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            "Administrator password reset failed: " +
                            string.Join("; ",
                                resetResult.Errors.Select(e => e.Description)));
                    }

                    // Clear any previous login lockout.
                    var unlockResult =
                        await userManager.SetLockoutEndDateAsync(user, null);

                    if (!unlockResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            string.Join("; ",
                                unlockResult.Errors.Select(e => e.Description)));
                    }

                    var failedCountResult =
                        await userManager.ResetAccessFailedCountAsync(user);

                    if (!failedCountResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            string.Join("; ",
                                failedCountResult.Errors.Select(e => e.Description)));
                    }

                    Console.WriteLine(
                        "ADMIN CHECK: Password reset successful.");
                }
            }

            // STEP 6: Ensure the user has the Administrator role.
            if (!await userManager.IsInRoleAsync(user, roleName))
            {
                var roleResult =
                    await userManager.AddToRoleAsync(user, roleName);

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Administrator role assignment failed: " +
                        string.Join("; ",
                            roleResult.Errors.Select(e => e.Description)));
                }

                Console.WriteLine(
                    "ADMIN CHECK: Administrator role assigned.");
            }

            Console.WriteLine(
                "ADMIN CHECK: Administrator setup completed.");
        }
    }
}