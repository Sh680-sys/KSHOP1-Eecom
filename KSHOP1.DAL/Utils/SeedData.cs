using KSHOP1.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace KSHOP1.DAL.Utils
{
    public class SeedData : ISeedData
    {
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public SeedData(ApplicationDbContext context,
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;


        }

        public async Task DataSeedingAsync()
        {
            if ((await _context.Database.GetPendingMigrationsAsync())!=null)
            {
                await _context.Database.MigrateAsync();
            }
            if (!await _context.Categories.AnyAsync())
            {
                await _context.Categories.AddRangeAsync(
                    new Category { Name = "Electronics" },
                                            new Category { Name = "Clothing" },
                                            new Category { Name = "Home & Kitchen" });
            }
            if (!await _context.Brands.AnyAsync())
            {
                await _context.Brands.AddRangeAsync(new Brand { Name = "Apple",Image="Apple" },
                                        new Brand { Name = "Nike" ,Image= "Nike" },
                                        new Brand { Name = "Samsung" ,Image="Samsung" });
            }
            await _context.SaveChangesAsync();





        }
        public async Task IdentityDataSeedingAsync()
        {
            if (!await _roleManager.Roles.AnyAsync())
            {
                await _roleManager.CreateAsync(new IdentityRole { Name = "Admin" });
                await _roleManager.CreateAsync(new IdentityRole { Name = "SuperAdmain" });
                await _roleManager.CreateAsync(new IdentityRole { Name = "Customer" });

            }



           
            if (!await _userManager.Users.AnyAsync())
            {
                var user1 = new ApplicationUser
                {
                    UserName = "Shatha",
                    Email = "shathakhader06@gmail.com",
                    FullName = "Shatha khader",
                    PhoneNumber = "0595732417",
                    EmailConfirmed = true

                };
                var user2 = new ApplicationUser
                {
                    UserName = "dima",
                    Email = "dima@gmail.com",
                    FullName = "dima samer",
                    PhoneNumber = "0598888888",
                    EmailConfirmed = true

                };
                var user3 = new ApplicationUser
                {
                    UserName = "lolo",
                    Email = "lolo@gmail.com",
                    FullName = "lolo mansour",
                    PhoneNumber = "05949999999",
                    EmailConfirmed = true

                };
                await _userManager.CreateAsync(user1, "Shatha");
                await _userManager.CreateAsync(user2, "lolo");
                await _userManager.CreateAsync(user3, "dima");

                await _userManager.AddToRoleAsync(user1, "Admin");
                await _userManager.AddToRoleAsync(user2, "SuperAdmain");
                await _userManager.AddToRoleAsync(user3, "Customer");
            }
            await _context.SaveChangesAsync();

        }
    }
}
