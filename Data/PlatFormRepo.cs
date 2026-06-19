using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PlaformSerice.Models;

namespace PlaformSerice.Data
{
    public class PlatFormRepo : IPlatFormRepo
    {
        private readonly AppDbContext dbContext;

        public PlatFormRepo(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public void CreatePlatform(Platform platform)
        {
            if(platform == null)
            {
                throw new ArgumentNullException(nameof(platform));
            }

            dbContext.Add(platform);
        }

        public IEnumerable<Platform> GetAllPlatForms()
        {
            return dbContext.Platforms.ToList();
        }

        public Platform GetPlatFormById(int id)
        {
           return dbContext.Platforms.FirstOrDefault(x => x.ID == id)!;
        }

        public bool SaveChange()
        {
           return (dbContext.SaveChanges() >= 0);
        }
    }
}