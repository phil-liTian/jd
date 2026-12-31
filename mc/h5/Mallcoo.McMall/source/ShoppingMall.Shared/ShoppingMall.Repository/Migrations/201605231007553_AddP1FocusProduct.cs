namespace ShoppingMall.Repository.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddP1FocusProduct : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.product", "PutawayStartTime", c => c.DateTime(precision: 0));
            AddColumn("dbo.product", "PutawayEndTime", c => c.DateTime(precision: 0));
        }
        
        public override void Down()
        {
            DropColumn("dbo.product", "PutawayEndTime");
            DropColumn("dbo.product", "PutawayStartTime");
        }
    }
}
