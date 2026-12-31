using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config
{
    /// <summary>
    /// 商品分类关系表
    /// </summary>
    public class ProductCategoryConfig: EntityTypeConfiguration<ProductCategory>
    {
        public ProductCategoryConfig()
        {
            this.ToTable("product_category");
        }
    }
}
