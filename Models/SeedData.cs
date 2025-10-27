using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
// using tapioca.Data;
// using System;
// using System.Linq;

namespace tapioca.Models;

public static class SeedData
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new DatabaseContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<DatabaseContext>>()))
        {
            // Look for any movies.
            if (context.User.Any())
            {
                return;   // DB has been seeded
            }
            context.User.AddRange(
                new User
                {
                    Name = "bruh",
                    Password = "1234"
                },
                new User
                {
                    Name = "bruh2",
                    Password = "5678"
                }
            );
            context.SaveChanges();
        }
    }
}