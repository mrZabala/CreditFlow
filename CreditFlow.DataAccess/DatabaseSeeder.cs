using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CreditFlow.Common.Helpers;
using CreditFlow.Domain.Entities.Auth;
using Microsoft.EntityFrameworkCore;

namespace CreditFlow.DataAccess
{
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(CreditFlowDbContext context, string adminPassword, CancellationToken cancellationToken = default)
        {
            await context.Database.EnsureCreatedAsync(cancellationToken);
            var roleNames = new[] { "Admin", "Analyst", "Collector" };
            foreach (var roleName in roleNames)
            {
                var role = await context.Roles.FirstOrDefaultAsync(x => x.Name == roleName, cancellationToken);
                if (role == null)
                    context.Roles.Add(new Role { Name = roleName, Description = "Rol predeterminado de CreditFlow" });
                else if (role.IsDeleted)
                {
                    role.IsDeleted = false;
                    role.Active = true;
                }
            }
            await context.SaveChangesAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(adminPassword)) return;
            var adminRole = await context.Roles.SingleAsync(x => x.Name == "Admin", cancellationToken);
            if (!await context.Users.AnyAsync(x => x.Username == "admin" || x.Email == "admin@creditflow.local", cancellationToken))
            {
                context.Users.Add(new User
                {
                    FullName = "Administrador CreditFlow",
                    Username = "admin",
                    Email = "admin@creditflow.local",
                    PasswordHash = PasswordHasher.Hash(adminPassword),
                    RoleId = adminRole.Id,
                    Active = true
                });
                await context.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
