using Microsoft.AspNetCore.Identity;

namespace StajProje.Data
{
    public static class DataSeeder
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole<int>> roleMgr)
        {
            var roles = new[] { "HrDirector", "HrSpecialist", "Applicant" };
            foreach (var role in roles)
            {
                if (!await roleMgr.RoleExistsAsync(role))
                    await roleMgr.CreateAsync(new IdentityRole<int>(role));
            }
        }
    }
}
