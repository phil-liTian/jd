namespace ShoppingMall.Repository.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddProduct_ExpensesTypeV2 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.order", "PostFeeToBonus", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.order", "TotalPoints3", c => c.Decimal(precision: 18, scale: 2));
            AlterColumn("dbo.order", "OrderThirdPartyProcess", c => c.Int());
            AlterColumn("dbo.order", "InventoryThirdType", c => c.Int());
            AlterColumn("dbo.product", "ExpensesType", c => c.Int());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.product", "ExpensesType", c => c.Int(nullable: false));
            AlterColumn("dbo.order", "InventoryThirdType", c => c.Int(nullable: false));
            AlterColumn("dbo.order", "OrderThirdPartyProcess", c => c.Int(nullable: false));
            AlterColumn("dbo.order", "TotalPoints3", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AlterColumn("dbo.order", "PostFeeToBonus", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
    }
}
