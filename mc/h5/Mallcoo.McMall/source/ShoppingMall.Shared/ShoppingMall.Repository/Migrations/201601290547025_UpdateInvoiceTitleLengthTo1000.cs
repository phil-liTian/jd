namespace ShoppingMall.Repository.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateInvoiceTitleLengthTo1000 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.order", "InvoiceTitle", c => c.String(maxLength: 1000, storeType: "nvarchar"));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.order", "InvoiceTitle", c => c.String(maxLength: 255, storeType: "nvarchar"));
        }
    }
}
