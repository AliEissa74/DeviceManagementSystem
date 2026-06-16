namespace DeviceManagement.DataAccess.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Categories",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.CategoryProperties",
                c => new
                    {
                        CategoryId = c.Int(nullable: false),
                        PropertyItemId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => new { t.CategoryId, t.PropertyItemId })
                .ForeignKey("dbo.Categories", t => t.CategoryId, cascadeDelete: true)
                .ForeignKey("dbo.PropertyItems", t => t.PropertyItemId, cascadeDelete: true)
                .Index(t => t.CategoryId)
                .Index(t => t.PropertyItemId);
            
            CreateTable(
                "dbo.PropertyItems",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PropertyDescription = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.DevicePropertyValues",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DeviceId = c.Int(nullable: false),
                        PropertyItemId = c.Int(nullable: false),
                        Value = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Devices", t => t.DeviceId, cascadeDelete: true)
                .ForeignKey("dbo.PropertyItems", t => t.PropertyItemId, cascadeDelete: true)
                .Index(t => t.DeviceId)
                .Index(t => t.PropertyItemId);
            
            CreateTable(
                "dbo.Devices",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        SerialNumber = c.String(nullable: false),
                        AcquisitionDate = c.DateTime(nullable: false),
                        Memo = c.String(),
                        CategoryId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Categories", t => t.CategoryId, cascadeDelete: true)
                .Index(t => t.CategoryId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.DevicePropertyValues", "PropertyItemId", "dbo.PropertyItems");
            DropForeignKey("dbo.DevicePropertyValues", "DeviceId", "dbo.Devices");
            DropForeignKey("dbo.Devices", "CategoryId", "dbo.Categories");
            DropForeignKey("dbo.CategoryProperties", "PropertyItemId", "dbo.PropertyItems");
            DropForeignKey("dbo.CategoryProperties", "CategoryId", "dbo.Categories");
            DropIndex("dbo.Devices", new[] { "CategoryId" });
            DropIndex("dbo.DevicePropertyValues", new[] { "PropertyItemId" });
            DropIndex("dbo.DevicePropertyValues", new[] { "DeviceId" });
            DropIndex("dbo.CategoryProperties", new[] { "PropertyItemId" });
            DropIndex("dbo.CategoryProperties", new[] { "CategoryId" });
            DropTable("dbo.Devices");
            DropTable("dbo.DevicePropertyValues");
            DropTable("dbo.PropertyItems");
            DropTable("dbo.CategoryProperties");
            DropTable("dbo.Categories");
        }
    }
}
