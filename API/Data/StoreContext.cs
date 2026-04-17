using Microsoft.EntityFrameworkCore;
using Restore.API.Entities;
using System;

namespace Restore.API.Data
{
    public class StoreContext : DbContext
    {
        public StoreContext(DbContextOptions options) : base(options)
        {
        }

         public required DbSet<Product> Products { get; set; }
    }
}