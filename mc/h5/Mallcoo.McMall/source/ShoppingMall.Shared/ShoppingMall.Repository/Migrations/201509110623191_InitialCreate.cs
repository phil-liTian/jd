namespace ShoppingMall.Repository.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.order_detail",
                c => new
                    {
                        ID = c.Long(nullable: false, identity: true),
                        OrderID = c.Long(nullable: false),
                        OrderNo = c.String(maxLength: 50, storeType: "nvarchar"),
                        OrderTradeID = c.Long(nullable: false),
                        OrderTradeNo = c.String(maxLength: 50, storeType: "nvarchar"),
                        SourceOrderDetailID = c.Long(nullable: false),
                        UID = c.Long(nullable: false),
                        ProductID = c.Long(nullable: false),
                        ProductName = c.String(maxLength: 100, storeType: "nvarchar"),
                        ProductSpecCode = c.String(maxLength: 100, storeType: "nvarchar"),
                        PropertyIds = c.String(unicode: false),
                        PropertyNames = c.String(maxLength: 100, storeType: "nvarchar"),
                        PropertyValueIds = c.String(maxLength: 100, storeType: "nvarchar"),
                        PropertyValueNames = c.String(maxLength: 100, storeType: "nvarchar"),
                        VipCode = c.String(maxLength: 50, storeType: "nvarchar"),
                        MarketPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DiscountPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SalePrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Points = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Quantity = c.Int(nullable: false),
                        SubTotalPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SubTotalPoints = c.Decimal(nullable: false, precision: 18, scale: 2),
                        BackQuantity = c.Int(nullable: false),
                        BackPrice = c.Double(nullable: false),
                        BackPoints = c.Double(nullable: false),
                        SubTotalPrice2 = c.Double(nullable: false),
                        SubTotalPoints2 = c.Double(nullable: false),
                        ClientRemark = c.String(unicode: false),
                        ExpensesType = c.Int(nullable: false),
                        OrderMode = c.Int(nullable: false),
                        OrderDetailStatus = c.Int(nullable: false),
                        MallID = c.Long(nullable: false),
                        ShopID = c.Long(nullable: false),
                        Status = c.Int(nullable: false),
                        CreateTime = c.DateTime(nullable: false, precision: 0),
                        UpdatorID = c.Long(nullable: false),
                        Updator = c.String(maxLength: 50, storeType: "nvarchar"),
                        UpdateTime = c.DateTime(nullable: false, precision: 0),
                        InventoryThirdType = c.Int(nullable: false),
                        OrderProcessState = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.order",
                c => new
                    {
                        ID = c.Long(nullable: false, identity: true),
                        OrderNo = c.String(maxLength: 50, storeType: "nvarchar"),
                        OrderTradeID = c.Long(nullable: false),
                        OrderTradeNo = c.String(maxLength: 50, storeType: "nvarchar"),
                        SourceOrderID = c.Long(nullable: false),
                        UID = c.Long(nullable: false),
                        TransportFormType = c.Int(nullable: false),
                        DeliverType = c.Int(nullable: false),
                        SendAddress = c.String(maxLength: 255, storeType: "nvarchar"),
                        Receiver = c.String(maxLength: 100, storeType: "nvarchar"),
                        ReceiverPhone = c.String(maxLength: 50, storeType: "nvarchar"),
                        ProvinceID = c.Int(nullable: false),
                        Province = c.String(maxLength: 100, storeType: "nvarchar"),
                        CityID = c.Int(nullable: false),
                        City = c.String(maxLength: 100, storeType: "nvarchar"),
                        DistrictID = c.Int(nullable: false),
                        District = c.String(maxLength: 100, storeType: "nvarchar"),
                        ReceiveAddress = c.String(maxLength: 255, storeType: "nvarchar"),
                        ZipCode = c.String(maxLength: 255, storeType: "nvarchar"),
                        UserRemark = c.String(maxLength: 255, storeType: "nvarchar"),
                        InvoiceIssuedType = c.Int(nullable: false),
                        InvoiceTitleType = c.Int(nullable: false),
                        InvoiceTitle = c.String(maxLength: 255, storeType: "nvarchar"),
                        InvoiceContent = c.String(maxLength: 255, storeType: "nvarchar"),
                        InvoiceNO = c.String(maxLength: 255, storeType: "nvarchar"),
                        ExpressComCode = c.String(maxLength: 255, storeType: "nvarchar"),
                        ExpressComName = c.String(maxLength: 255, storeType: "nvarchar"),
                        ExpressNumber = c.String(maxLength: 255, storeType: "nvarchar"),
                        OrderPoints = c.Decimal(nullable: false, precision: 18, scale: 2),
                        OrderPointsDeductionPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalPoints = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PostFee = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalPrice2 = c.Decimal(nullable: false, precision: 18, scale: 2),
                        BackTotalPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalPrice3 = c.Decimal(nullable: false, precision: 18, scale: 2),
                        BackTotalPoints = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalPoints2 = c.Decimal(nullable: false, precision: 18, scale: 2),
                        OrderMode = c.Int(nullable: false),
                        PayType = c.Int(nullable: false),
                        OrderStatus = c.Int(nullable: false),
                        OrderPayStatus = c.Int(nullable: false),
                        LogisticsStatus = c.Int(nullable: false),
                        IsComment = c.Boolean(nullable: false),
                        ReceiptTime = c.DateTime(precision: 0),
                        PayTime = c.DateTime(precision: 0),
                        ShipTime = c.DateTime(precision: 0),
                        ReceivingExtension = c.Long(),
                        MallID = c.Long(nullable: false),
                        ShopID = c.Long(nullable: false),
                        ClientRemark = c.String(unicode: false),
                        Desc = c.String(maxLength: 255, storeType: "nvarchar"),
                        OrderProcessState = c.Int(nullable: false),
                        DataSource = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        CreateTime = c.DateTime(nullable: false, precision: 0),
                        UpdatorID = c.Long(nullable: false),
                        Updator = c.String(maxLength: 255, storeType: "nvarchar"),
                        UpdateTime = c.DateTime(nullable: false, precision: 0),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.order_trade",
                c => new
                    {
                        ID = c.Long(nullable: false, identity: true),
                        UID = c.Long(nullable: false),
                        OrderTradeNo = c.String(maxLength: 100, storeType: "nvarchar"),
                        PaymentTradeNo = c.String(maxLength: 100, storeType: "nvarchar"),
                        OrderPayStatus = c.Int(nullable: false),
                        OrderMode = c.Int(nullable: false),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalPoints = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PayPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PayType = c.Int(nullable: false),
                        MallID = c.Long(nullable: false),
                        Desc = c.String(unicode: false),
                        PayDateTime = c.DateTime(precision: 0),
                        OrderProcessState = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        CreateTime = c.DateTime(nullable: false, precision: 0),
                        UpdatorID = c.Long(nullable: false),
                        Updator = c.String(maxLength: 100, storeType: "nvarchar"),
                        UpdateTime = c.DateTime(nullable: false, precision: 0),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.product",
                c => new
                    {
                        ID = c.Long(nullable: false, identity: true),
                        MallID = c.Long(nullable: false),
                        ShopID = c.Long(nullable: false),
                        ProductTypeID = c.Long(nullable: false),
                        BrandID = c.Long(nullable: false),
                        Name = c.String(maxLength: 100, storeType: "nvarchar"),
                        Code = c.String(maxLength: 50, storeType: "nvarchar"),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MarketPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Unit = c.String(maxLength: 10, storeType: "nvarchar"),
                        StoreCount = c.Long(nullable: false),
                        HasQtyLimit = c.Boolean(nullable: false),
                        QtyLimit = c.Int(nullable: false),
                        DeliverTemplateID = c.Long(nullable: false),
                        IsNeedBooking = c.Boolean(nullable: false),
                        IsAllowRefund = c.Boolean(nullable: false),
                        RefundDays = c.Long(),
                        CouponValidityDays = c.Long(),
                        DeliverType = c.Int(nullable: false),
                        OnSaleTime = c.DateTime(precision: 0),
                        OnSaleStatus = c.Int(nullable: false),
                        Status = c.Int(nullable: false),
                        CreatorID = c.Long(nullable: false),
                        Creator = c.String(maxLength: 50, storeType: "nvarchar"),
                        CreateTime = c.DateTime(nullable: false, precision: 0),
                        UpdatorID = c.Long(nullable: false),
                        Updator = c.String(maxLength: 50, storeType: "nvarchar"),
                        UpdateTime = c.DateTime(nullable: false, precision: 0),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.product_desc",
                c => new
                    {
                        ID = c.Long(nullable: false, identity: true),
                        ProductID = c.Long(nullable: false),
                        Desc = c.String(unicode: false),
                        RefundDesc = c.String(unicode: false),
                        Status = c.Int(nullable: false),
                        CreatorID = c.Long(nullable: false),
                        Creator = c.String(maxLength: 50, storeType: "nvarchar"),
                        CreateTime = c.DateTime(nullable: false, precision: 0),
                        UpdatorID = c.Long(nullable: false),
                        Updator = c.String(maxLength: 50, storeType: "nvarchar"),
                        UpdateTime = c.DateTime(nullable: false, precision: 0),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.product_property",
                c => new
                    {
                        ID = c.Long(nullable: false, identity: true),
                        ProductTypePropertyID = c.Long(nullable: false),
                        Name = c.String(maxLength: 40, storeType: "nvarchar"),
                        ProductID = c.Long(nullable: false),
                        Status = c.Int(nullable: false),
                        CreatorID = c.Long(nullable: false),
                        Creator = c.String(maxLength: 50, storeType: "nvarchar"),
                        CreateTime = c.DateTime(nullable: false, precision: 0),
                        UpdatorID = c.Long(nullable: false),
                        Updator = c.String(maxLength: 50, storeType: "nvarchar"),
                        UpdateTime = c.DateTime(nullable: false, precision: 0),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.product_property_value",
                c => new
                    {
                        ID = c.Long(nullable: false, identity: true),
                        ProductTypePropertyValueID = c.Long(nullable: false),
                        Name = c.String(maxLength: 40, storeType: "nvarchar"),
                        CustomerName = c.String(unicode: false),
                        ProductPropertyID = c.Long(nullable: false),
                        ProductTypePropertyID = c.Long(nullable: false),
                        ProductPropertyName = c.String(unicode: false),
                        ProductID = c.Long(nullable: false),
                        IsSale = c.Boolean(nullable: false),
                        IsColor = c.Boolean(nullable: false),
                        Value = c.String(unicode: false),
                        ImgUrl = c.String(unicode: false),
                        Status = c.Int(nullable: false),
                        CreatorID = c.Long(nullable: false),
                        Creator = c.String(maxLength: 50, storeType: "nvarchar"),
                        CreateTime = c.DateTime(nullable: false, precision: 0),
                        UpdatorID = c.Long(nullable: false),
                        Updator = c.String(maxLength: 50, storeType: "nvarchar"),
                        UpdateTime = c.DateTime(nullable: false, precision: 0),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.product_spec",
                c => new
                    {
                        ID = c.Long(nullable: false, identity: true),
                        ProductID = c.Long(nullable: false),
                        MallID = c.Long(nullable: false),
                        ShopID = c.Long(nullable: false),
                        PropertyIds = c.String(unicode: false),
                        BasePropertyIds = c.String(unicode: false),
                        PropertyNames = c.String(unicode: false),
                        PropertyValueIds = c.String(unicode: false),
                        BasePropertyValueIds = c.String(unicode: false),
                        PropertyValueNames = c.String(unicode: false),
                        StoreCount = c.Long(nullable: false),
                        SaleCount = c.Long(nullable: false),
                        Code = c.String(maxLength: 40, storeType: "nvarchar"),
                        IsDefault = c.Boolean(nullable: false),
                        Status = c.Int(nullable: false),
                        CreatorID = c.Long(nullable: false),
                        Creator = c.String(maxLength: 50, storeType: "nvarchar"),
                        CreateTime = c.DateTime(nullable: false, precision: 0),
                        UpdatorID = c.Long(nullable: false),
                        Updator = c.String(maxLength: 50, storeType: "nvarchar"),
                        UpdateTime = c.DateTime(nullable: false, precision: 0),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.product_spec_expenses",
                c => new
                    {
                        ID = c.Long(nullable: false, identity: true),
                        ProductID = c.Long(nullable: false),
                        ProductSpecID = c.Long(nullable: false),
                        ExpensesType = c.Int(nullable: false),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Points = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Status = c.Int(nullable: false),
                        CreatorID = c.Long(nullable: false),
                        Creator = c.String(maxLength: 50, storeType: "nvarchar"),
                        CreateTime = c.DateTime(nullable: false, precision: 0),
                        UpdatorID = c.Long(nullable: false),
                        Updator = c.String(maxLength: 50, storeType: "nvarchar"),
                        UpdateTime = c.DateTime(nullable: false, precision: 0),
                    })
                .PrimaryKey(t => t.ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.product_spec_expenses");
            DropTable("dbo.product_spec");
            DropTable("dbo.product_property_value");
            DropTable("dbo.product_property");
            DropTable("dbo.product_desc");
            DropTable("dbo.product");
            DropTable("dbo.order_trade");
            DropTable("dbo.order");
            DropTable("dbo.order_detail");
        }
    }
}
