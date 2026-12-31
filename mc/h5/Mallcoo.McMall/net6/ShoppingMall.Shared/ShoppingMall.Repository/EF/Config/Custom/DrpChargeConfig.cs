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
    /// 费用表
    /// </summary>
    public class DrpChargeConfig : EntityTypeConfiguration<DrpCharge>
    {
        public DrpChargeConfig()
        {
            this.ToTable("drp_charge");
        }
    }
}
