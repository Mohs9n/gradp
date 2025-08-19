using Beam.Entities.Users;
using Microsoft.AspNetCore.Identity;

namespace Beam.Data.Persistance.Seeder;

internal class UsersSeeder(UserManager<User> userManager) : ISeeder
{
    public int ExecutionOrder { get; set; } = 1;

    public async Task SeedAsync()
    {
        List<User> users =
        [
            new Admin
            {
                Id = "00000000-0000-0000-0000-000000000001",
                Firstname = "Admin",
                Lastname = "Admin",
                UserName = "admin@test.com",
                Email = "admin@test.com",
                EmailConfirmed = true,
                IsProfileCompleted = true,
            },
            // new Patient
            // {
            //     Firstname = "Patient",
            //     Lastname = "Patient",
            //     UserName = "patient@test.com",
            //     Email = "patient@test.com",
            //     EmailConfirmed = true,
            // },
            // new Doctor
            // {
            //     Firstname = "Doctor",
            //     Lastname = "Doctor",
            //     UserName = "doctor@test.com",
            //     Email = "doctor@test.com",
            //     EmailConfirmed = true,
            // },
        ];

        foreach (var user in users)
        {
            if (await userManager.FindByEmailAsync(user.Email!) is not null)
                continue;
            var result = await userManager.CreateAsync(user, "P@ssw0rd");
            if (!result.Succeeded)
                Console.WriteLine(
                    $"Failed to seed user {user.Email}, with errors: {string.Join(", ", result.Errors.Select(x => x.Description))}"
                );
        }
    }
}
