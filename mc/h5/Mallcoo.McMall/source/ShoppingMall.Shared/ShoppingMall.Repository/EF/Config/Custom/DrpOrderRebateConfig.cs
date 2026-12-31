using ShoppingMall.Entity.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config.Custom
{
   public class DrpOrderRebateConfig : EntityTypeConfiguration<DrpOrderRebate>
    {
        public DrpOrderRebateConfig()
        {
            this.ToTable("drp_customer_order_rebate");
        }
    }
}
