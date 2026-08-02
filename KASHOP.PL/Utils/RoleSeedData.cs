using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KASHOP.PL.Utils
{
    public class RoleSeedData : ISeedData
    {   
        private readonly RoleManager<IdentityRole> _roleManager;    
        public RoleSeedData(RoleManager<IdentityRole> roleManager) {
            _roleManager = roleManager;
        }
        public async Task DataSeed()
        {
            string[] roles = { "SuperAdmin" , "Admin", "User" };
            foreach (var role in roles) 
            {
                if ( !await _roleManager.Roles.AnyAsync())
                {
                    foreach(var roleName in roles)
                    {
                            await _roleManager.CreateAsync(new IdentityRole(roleName));
                    }
                }
            }
        }
    }
}
