namespace ShoppingMall.Repository.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPrepaidCard1 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.product", "ProductPrepaidType", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.product", "ProductPrepaidType");
        }
    }
}
