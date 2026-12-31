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
    /// 分销退单关系表
    /// </summary>
    public class DrpOrderReturnConfig : EntityTypeConfiguration<DrpOrderReturn>
    {
        public DrpOrderReturnConfig()
        {
            this.ToTable("drp_customer_order_return");
        }
    }
}
