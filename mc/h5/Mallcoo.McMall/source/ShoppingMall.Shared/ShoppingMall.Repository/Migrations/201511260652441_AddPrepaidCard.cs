namespace ShoppingMall.Repository.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPrepaidCard : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.order_detail", "ProductPrepaidType", c => c.Int(nullable: false));
            AddColumn("dbo.order", "IsPrepaidCard", c => c.Boolean(nullable: false));
            AddColumn("dbo.order", "IdentityName", c => c.String(maxLength: 50, storeType: "nvarchar"));
            AddColumn("dbo.order", "IdentityNo", c => c.String(maxLength: 18, storeType: "nvarchar"));
        }
        
        public override void Down()
        {
            DropColumn("dbo.order", "IdentityNo");
            DropColumn("dbo.order", "IdentityName");
            DropColumn("dbo.order", "IsPrepaidCard");
            DropColumn("dbo.order_detail", "ProductPrepaidType");
        }
    }
}
