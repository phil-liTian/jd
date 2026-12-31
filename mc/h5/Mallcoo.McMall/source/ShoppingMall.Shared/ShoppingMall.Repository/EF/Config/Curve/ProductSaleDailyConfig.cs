using ShoppingMall.Entity.Custom.Curve;
using System.Data.Entity.ModelConfiguration;

namespace ShoppingMall.Repository.EF.Config.Curve
{
    public class ProductSaleDailyConfig : EntityTypeConfiguration<ProductSaleDaily>
    {
        public ProductSaleDailyConfig()
        {
            this.ToTable("product_sale_daily");
        }
    }
}
