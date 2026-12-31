namespace ShoppingMall.Repository.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddOrderProductRemark : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.order_detail", "ProductRemark1", c => c.String(unicode: false));
            AddColumn("dbo.order_detail", "ProductRemark2", c => c.String(unicode: false));
            AddColumn("dbo.product", "Remark1", c => c.String(unicode: false));
            AddColumn("dbo.product", "Remark2", c => c.String(unicode: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.product", "Remark2");
            DropColumn("dbo.product", "Remark1");
            DropColumn("dbo.order_detail", "ProductRemark2");
            DropColumn("dbo.order_detail", "ProductRemark1");
        }
    }
}
