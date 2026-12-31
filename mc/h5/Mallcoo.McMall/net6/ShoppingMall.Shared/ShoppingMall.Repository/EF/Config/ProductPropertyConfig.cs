using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config
{
    public class ProductPropertyConfig : EntityTypeConfiguration<ProductProperty>
    {
        public ProductPropertyConfig()
        {
            this.ToTable("product_property");
            this.Property(r => r.Name).HasMaxLength(40);
            this.Property(r => r.Creator).HasMaxLength(50);
            this.Property(r => r.Updator).HasMaxLength(50); 

        }
    }
}
