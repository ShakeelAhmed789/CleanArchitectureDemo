using CleanArchitectureDemo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CleanArchitectureDemo.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }

        //public DbSet<Product> Products => Set<Product>();
        public DbSet<Product> Products { get; set; } = null!;
        //public DbSet<Product> Products { get; set; }
    }
}
