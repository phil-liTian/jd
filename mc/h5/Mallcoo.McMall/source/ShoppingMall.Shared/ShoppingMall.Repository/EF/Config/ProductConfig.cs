using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config
{
    public class ProductConfig : EntityTypeConfiguration<Product>
    {
        public ProductConfig()
        {
            this.ToTable("product");
            this.Property(r => r.Name).HasMaxLength(100);
            this.Property(r => r.Code).HasMaxLength(50);
            this.Property(r => r.Unit).HasMaxLength(10);
            this.Property(r => r.Creator).HasMaxLength(50);
            this.Property(r => r.Updator).HasMaxLength(50);
            //this.Ignore(r => r.Bonus);
        }
    }
}
