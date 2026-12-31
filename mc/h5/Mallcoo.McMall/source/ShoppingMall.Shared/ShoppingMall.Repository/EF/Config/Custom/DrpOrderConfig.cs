using ShoppingMall.Entity.Custom.YOD;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Repository.EF.Config.Custom
{
    /// <summary>
    /// 分销订单
    /// </summary>
    public class DrpOrderConfig : EntityTypeConfiguration<DrpOrder>
    {
        public DrpOrderConfig() {
            this.ToTable("drp_customer_order");
        }
    }
}
