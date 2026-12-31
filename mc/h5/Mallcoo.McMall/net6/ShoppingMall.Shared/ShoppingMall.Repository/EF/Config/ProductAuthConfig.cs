using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config
{
    public class ProductAuthConfig : EntityTypeConfiguration<ProductAuth>
    {
        /// <summary>
        /// 商品会员权限
        /// </summary>
        public ProductAuthConfig()
        {
            this.ToTable("product_auth");
            this.Property(r => r.Creator).HasMaxLength(50);
            this.Property(r => r.Updator).HasMaxLength(50);
        }
    }
}
