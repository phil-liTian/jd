namespace ShoppingMall.Repository.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddProudctCodeAndProducntRank : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.order_detail", "ProductCode", c => c.String(maxLength: 50, storeType: "nvarchar"));
            AddColumn("dbo.product", "Rank", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.product", "Rank");
            DropColumn("dbo.order_detail", "ProductCode");
        }
    }
}
