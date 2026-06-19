using System;
using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using PlaformSerice.Models;

namespace PlaformSerice.Data
{
    public static class PrepData
    {
        public static void PrePopulation(IApplicationBuilder app)
        {
            using( var serviceScope = app.ApplicationServices.CreateScope())
            {
                SeedData(serviceScope.ServiceProvider.GetService<AppDbContext>()!);
            }
        }

        public static void SeedData(AppDbContext dbContext)
        {
            if(!dbContext.Platforms.Any())
            {
                Console.WriteLine("Seeding Data");

                dbContext.Platforms.AddRange(
                new Platform{Name = "Dotnet" , Publisher= "Microsoft" , Cost ="Free"},
                new Platform{Name = "SQL Servefr Express" , Publisher= "Microsoft" , Cost ="Free"},
                new Platform{Name = "Kubernetes" , Publisher= "Cloud Native Platform" , Cost ="Free"});
                
                dbContext.SaveChanges();
            }
            else
            {
                Console.WriteLine("We already have Data");
            }
        }
    }
}