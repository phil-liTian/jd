namespace ShoppingMall.Repository.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddProduct_ExpensesType : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.order", "PostFeeToBonus", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.order", "TotalPoints3", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.order", "OrderThirdPartyProcess", c => c.Int(nullable: false));
            AddColumn("dbo.order", "InventoryThirdType", c => c.Int(nullable: false));
            AddColumn("dbo.product", "Bonus", c => c.Decimal(precision: 18, scale: 2));
            AddColumn("dbo.product", "ExpensesType", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.product", "ExpensesType");
            DropColumn("dbo.product", "Bonus");
            DropColumn("dbo.order", "InventoryThirdType");
            DropColumn("dbo.order", "OrderThirdPartyProcess");
            DropColumn("dbo.order", "TotalPoints3");
            DropColumn("dbo.order", "PostFeeToBonus");
        }
    }
}
