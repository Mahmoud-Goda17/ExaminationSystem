using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Contracts;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Presistence.Data;

namespace Presistence
{
    public class DbInitializer : IDbInitializer
    {
        private readonly ExamenationSystemDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public DbInitializer(ExamenationSystemDbContext context,UserManager<AppUser> userManager,RoleManager<IdentityRole> roleManager )
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public UserManager<AppUser> UserManager { get; }

        public async Task InitializeIdentityAsync()
        {
            if (_context.Database.GetPendingMigrations().Any())
            {
                await _context.Database.MigrateAsync();
            }
            if(!_userManager.Users.Any())
            {
                var Adminuser = new AppUser()
                {
                    FullName = "Admin",
                    UserName = "Admin",
                    Email = "Admin@gmail.com",
                };
                await _userManager.CreateAsync(Adminuser, "P@ssW0rd");
                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole()
                    {
                        Name = "Admin"
                    });
                }

                await _userManager.AddToRoleAsync(Adminuser, "Admin");

            }

        }
    }
}
