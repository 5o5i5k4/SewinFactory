using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DataAcces
{
    public class DataBase : DbContext
    {
        public Microsoft.EntityFrameworkCore.DbSet<Product> Products { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<Seamstress> Seamstresses { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<SewingAssignment> SewingAssignments { get; set; }
        public Microsoft.EntityFrameworkCore.DbSet<WeeklySalaryEntry> WeeklySalaryEntries { get; set; }

        public DataBase(DbContextOptions<DataBase> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Fluent API настройка по необходимости
        }
    }
}
