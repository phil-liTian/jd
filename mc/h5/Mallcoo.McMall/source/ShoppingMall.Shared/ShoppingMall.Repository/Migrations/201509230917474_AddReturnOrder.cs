namespace ShoppingMall.Repository.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddReturnOrder : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.order_return",
                c => new
                    {
                        ID = c.Long(nullable: false, identity: true),
                        OrderID = c.Long(nullable: false),
                        UID = c.Long(nullable: false),
                        MallID = c.Long(nullable: false),
                        ShopID = c.Long(nullable: false),
                        ShopName = c.String(maxLength: 255, storeType: "nvarchar"),
                        OrderNo = c.String(unicode: false),
                        ReturnAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ReturnNote = c.String(maxLength: 255, storeType: "nvarchar"),
                        ReturnPhoto = c.String(unicode: false),
                        ApplyReturnTime = c.DateTime(nullable: false, precision: 0),
                        CheckReturnTime = c.DateTime(precision: 0),
                        ReturnedTime = c.DateTime(precision: 0),
                        ReturnReason = c.String(maxLength: 255, storeType: "nvarchar"),
                        RejectReason = c.String(maxLength: 255, storeType: "nvarchar"),
                        ReturnOrderStatus = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        CreateTime = c.DateTime(nullable: false, precision: 0),
                        UpdatorID = c.Long(nullable: false),
                        Updator = c.String(maxLength: 128, storeType: "nvarchar"),
                        UpdateTime = c.DateTime(nullable: false, precision: 0),
                    })
                .PrimaryKey(t => t.ID);
            
            AddColumn("dbo.order", "IsRefund", c => c.Boolean(nullable: false));
            AddColumn("dbo.order", "IsRefunding", c => c.Boolean(nullable: false));
            AddColumn("dbo.order", "IsAllRefund", c => c.Boolean(nullable: false));
            DropColumn("dbo.order", "OrderMode");
        }
        
        public override void Down()
        {
            AddColumn("dbo.order", "OrderMode", c => c.Int(nullable: false));
            DropColumn("dbo.order", "IsAllRefund");
            DropColumn("dbo.order", "IsRefunding");
            DropColumn("dbo.order", "IsRefund");
            DropTable("dbo.order_return");
        }
    }
}
