using CardTrader.DataAccess.Models;
using Microsoft.AspNetCore.Identity;

namespace CardTrader.DataAccess.Seeding;

internal static class UserSeeder
{
    public static async Task SeedAsync(UserManager<User> userManager)
    {
        // Test user data
        const string testUserName = "testuser";
        const string testEmail = "test@example.com";
        const string testPassword = "Test@123";

        // Confirm user to be seeded does not exist
        var testUser = await userManager.FindByEmailAsync(testEmail);
        if (testUser is not null)
            return;

        // Create test user
        testUser = new User { UserName = testUserName, Email = testEmail };
        var result = await userManager.CreateAsync(testUser, testPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(" ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Test user seeding failed: {errors}");
        }
    }
}
