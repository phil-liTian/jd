using ShoppingMall.Entity.Custom.Curve;
using System.Data.Entity.ModelConfiguration;

namespace ShoppingMall.Repository.EF.Config.Curve
{
    public class ProductSaleTotalConfig : EntityTypeConfiguration<ProductSaleTotal>
    {
        public ProductSaleTotalConfig()
        {
            this.ToTable("product_sale_total");
        }
    }
}
