namespace DeviceManagement.DataAccess.Migrations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<DeviceManagement.DataAccess.Data.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(DeviceManagement.DataAccess.Data.ApplicationDbContext context)
        {
            //seed data for categories
            context.Categories.AddOrUpdate(
                c => c.Name,
                new Models.Category { Name = "Laptops" },
                new Models.Category { Name = "Smartphones" },
                new Models.Category { Name = "Tablets" }
            );
            //seed data for property items
            context.PropertyItems.AddOrUpdate(
                p => p.PropertyDescription,
                new Models.PropertyItem { PropertyDescription = "RAM" },
                new Models.PropertyItem { PropertyDescription = "Storage" },
                new Models.PropertyItem { PropertyDescription = "Screen Size" },
                new Models.PropertyItem { PropertyDescription = "Battery Life" },
                new Models.PropertyItem { PropertyDescription = "Operating System" }
            );

            context.SaveChanges();


            //seed data for category properties

            //we use a dictionary to define the mapping between categories and their properties to avoid hardcoding multiple times
            var categoryMapping = new Dictionary<string, List<string>>
            {
                {
                    "Laptops",
                    new List<string> { "RAM", "Storage", "Screen Size", "Battery Life", "Operating System" }
                },
                {
                    "Smartphones",
                    new List<string> { "RAM", "Storage", "Screen Size", "Battery Life" }
                },
                {
                    "Tablets",
                    new List<string> { "RAM", "Storage", "Screen Size" }
                }
            };

            // looping through dectionary to create the relationships in the CategoryProperties table
            foreach (var map in categoryMapping)
            {
                string categoryName = map.Key;
                List<string> propertyNames = map.Value;

                
                var category = context.Categories.FirstOrDefault(x => x.Name == categoryName);
                if (category == null) continue;

                
                var properties = context.PropertyItems
                                        .Where(x => propertyNames.Contains(x.PropertyDescription))
                                        .ToList();

                foreach (var property in properties)
                {
                   
                    bool exists = context.CategoryProperties.Any(x =>
                        x.CategoryId == category.Id &&
                        x.PropertyItemId == property.Id
                    );

                    if (!exists)
                    {
                        context.CategoryProperties.Add(new Models.CategoryProperty
                        {
                            CategoryId = category.Id,
                            PropertyItemId = property.Id
                        });
                    }
                }
            }

            context.SaveChanges();
        }
    }
}
