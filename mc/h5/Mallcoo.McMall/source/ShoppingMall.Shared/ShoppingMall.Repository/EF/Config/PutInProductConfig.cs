using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity.ModelConfiguration;
using ShoppingMall.Entity;

namespace ShoppingMall.Repository.EF.Config
{
    public  class PutInProductConfig : EntityTypeConfiguration<PutInProduct>
    {
        /// <summary>
        /// 库存投放
        /// </summary>
        public PutInProductConfig()
        {
            this.ToTable("putinproduct");
            this.Property(r => r.Creator).HasMaxLength(50);
            this.Property(r => r.Updator).HasMaxLength(50);
        }
    }
}
