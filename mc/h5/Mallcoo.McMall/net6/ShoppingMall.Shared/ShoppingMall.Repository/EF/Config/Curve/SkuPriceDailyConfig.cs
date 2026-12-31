using ShoppingMall.Entity.Custom.Curve;
using System.Data.Entity.ModelConfiguration;

namespace ShoppingMall.Repository.EF.Config.Curve
{
    public class SkuPriceDailyConfig : EntityTypeConfiguration<SkuPriceDaily>
    {
        public SkuPriceDailyConfig()
        {
            this.ToTable("sku_price_daily");
        }
    }
}
