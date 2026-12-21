using Microsoft.AspNetCore.Identity;

namespace PersonalTaskManager.Application.Services
{
    public class IdentitySeedService
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public IdentitySeedService(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task SeedRolesAsync()
        {
            if(! await _roleManager.RoleExistsAsync("Admin"))
            {
                var result = await _roleManager.CreateAsync(new IdentityRole("Admin"));
                if (!result.Succeeded)
                {
                    throw new Exception("Failed to create the admin role.");
                }
            }

          

            if(!await _roleManager.RoleExistsAsync("User"))
            {
                var result = await _roleManager.CreateAsync(new IdentityRole("User"));
                if(!result.Succeeded)
                {
                    throw new Exception("Failed to create the user role.");
                }
            }

           
        }
    }
}
