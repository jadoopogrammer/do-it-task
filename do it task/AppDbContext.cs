using do_it_task;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace SmartMartWinForms.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<SalesRecord> SalesRecords => Set<SalesRecord>();

        // Edit this connection string if you want to use a different server
        private const string ConnectionString = @"Data Source=DESKTOP-IRU9U7F;Initial Catalog=SmartMartDb;Integrated Security=True;Trust Server Certificate=True";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConnectionString);
        }

        public AppDbContext()
        {
            // Ensure DB exists & seed sample data
            Database.EnsureCreated();
            SeedIfEmpty();
        }

        private void SeedIfEmpty()
        {
            if (Customers.Any() || Products.Any() || SalesRecords.Any())
                return;

            // Seed customers
            var c1 = new Customer { Name = "Ali Khan", City = "Lahore" };
            var c2 = new Customer { Name = "Nida Malik", City = "Karachi" };
            var c3 = new Customer { Name = "Bilal Ahmed", City = "Islamabad" };
            Customers.AddRange(c1, c2, c3);
            SaveChanges();

            // Seed products
            var p1 = new Product { ProductName = "Milk 1L", Category = "Dairy" };
            var p2 = new Product { ProductName = "Bread", Category = "Bakery" };
            var p3 = new Product { ProductName = "Eggs 12pc", Category = "Dairy" };
            var p4 = new Product { ProductName = "Shampoo 200ml", Category = "Personal Care" };
            Products.AddRange(p1, p2, p3, p4);
            SaveChanges();

            // Seed sales (5 records)
            SalesRecords.AddRange(
                new SalesRecord { CustomerId = c1.CustomerId, ProductId = p1.ProductId, SaleDate = DateTime.Today.AddDays(-5) },
                new SalesRecord { CustomerId = c1.CustomerId, ProductId = p2.ProductId, SaleDate = DateTime.Today.AddDays(-4) },
                new SalesRecord { CustomerId = c2.CustomerId, ProductId = p3.ProductId, SaleDate = DateTime.Today.AddDays(-2) },
                new SalesRecord { CustomerId = c2.CustomerId, ProductId = p1.ProductId, SaleDate = DateTime.Today.AddDays(-1) },
                new SalesRecord { CustomerId = c1.CustomerId, ProductId = p4.ProductId, SaleDate = DateTime.Today } // total 5
            );
            SaveChanges();
        }
    }
}
