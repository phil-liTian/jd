using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config
{
    public class SeckillProductConfig : EntityTypeConfiguration<SeckillProduct>
    {
        public SeckillProductConfig()
        {
            this.ToTable("seckill_product");
        }
    }
}
