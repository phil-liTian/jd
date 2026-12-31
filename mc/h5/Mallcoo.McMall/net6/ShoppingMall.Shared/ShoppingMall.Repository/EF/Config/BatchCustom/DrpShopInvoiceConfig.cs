using ShoppingMall.Entity.BatchCustom;
using System.Data.Entity.ModelConfiguration;


namespace ShoppingMall.Repository.EF.Config.BatchCustom
{
    public class DrpShopInvoiceConfig : EntityTypeConfiguration<DrpShopInvoice>
    {
        public DrpShopInvoiceConfig()
        {
            this.ToTable("drp_shop_invoice");
        }
    }
}
