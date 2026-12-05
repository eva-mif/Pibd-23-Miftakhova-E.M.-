using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using RentalApp.Entities;
using System.Collections.Generic;

namespace RentalApp
{
    public class DataContext : DbContext
    {
        public DbSet<Client> Clients { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<MediaProduct> MediaProducts { get; set; }
        public DbSet<Rental> Rentals { get; set; }
        public DbSet<RentalItem> RentalItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Используем SQLite (база создастся в папке bin/Debug)
            optionsBuilder.UseSqlite("Data Source=RentalDB.db");
        }
    }
}