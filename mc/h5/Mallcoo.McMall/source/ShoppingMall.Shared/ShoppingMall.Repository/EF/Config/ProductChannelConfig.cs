using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config
{
    public class ProductChannelConfig : EntityTypeConfiguration<ProductChannel>
    {
        /// <summary>
        /// 渠道
        /// </summary>
        public ProductChannelConfig()
        {
            this.ToTable("product_channel");
            this.Property(r => r.Name).HasMaxLength(40);
            this.Property(r => r.Comment).HasMaxLength(400);
            this.Property(r => r.Creator).HasMaxLength(50);
            this.Property(r => r.Updator).HasMaxLength(50);
        }
    }
}
