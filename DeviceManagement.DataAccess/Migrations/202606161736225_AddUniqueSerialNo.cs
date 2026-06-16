namespace DeviceManagement.DataAccess.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddUniqueSerialNo : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Devices", "SerialNumber", c => c.String(nullable: false, maxLength: 100));
            CreateIndex("dbo.Devices", "SerialNumber", unique: true);
        }
        
        public override void Down()
        {
            DropIndex("dbo.Devices", new[] { "SerialNumber" });
            AlterColumn("dbo.Devices", "SerialNumber", c => c.String(nullable: false));
        }
    }
}
