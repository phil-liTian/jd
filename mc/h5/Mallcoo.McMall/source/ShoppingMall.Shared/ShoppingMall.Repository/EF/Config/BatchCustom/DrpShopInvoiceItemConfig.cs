using ShoppingMall.Entity.BatchCustom;
using System.Data.Entity.ModelConfiguration;

namespace ShoppingMall.Repository.EF.Config.BatchCustom
{
    public class DrpShopInvoiceItemConfig : EntityTypeConfiguration<DrpShopInvoiceItem>
    {
        public DrpShopInvoiceItemConfig()
        {
            this.ToTable("drp_shop_invoice_item");
        }
    }
}
