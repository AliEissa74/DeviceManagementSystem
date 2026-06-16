using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeviceManagement.DataAccess.Models;

namespace DeviceManagement.DataAccess.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext() : base("name=DefaultConnection")
        {
        }
        public DbSet<Device> Devices { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<PropertyItem> PropertyItems { get; set; }
        public DbSet<DevicePropertyValue> DevicePropertyValues { get; set; }
        public DbSet<CategoryProperty> CategoryProperties { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Configure composite primary key for CategoryProperty
            modelBuilder.Entity<CategoryProperty>()
                .HasKey(cp => new { cp.CategoryId, cp.PropertyItemId });

            base.OnModelCreating(modelBuilder);
        }
    }
}
