using ShoppingMall.Entity.Custom.Curve;
using System.Data.Entity.ModelConfiguration;

namespace ShoppingMall.Repository.EF.Config.Curve
{
    public class ProductSaleDetailConfig : EntityTypeConfiguration<ProductSaleDetail>
    {
        public ProductSaleDetailConfig()
        {
            this.ToTable("product_sale_detail");
        }
    }
}
