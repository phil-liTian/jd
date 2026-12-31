using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Entity;
using System.Data.Entity.ModelConfiguration;

namespace ShoppingMall.Repository.EF.Config
{
    public class ProductDescConfig : EntityTypeConfiguration<ProductDesc>
    {
        public ProductDescConfig()
        {
            this.ToTable("product_desc");
            this.Property(r => r.Creator).HasMaxLength(50);
            this.Property(r => r.Updator).HasMaxLength(50);
        }
    }
}
