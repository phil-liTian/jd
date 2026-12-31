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
    /// 订单变更记录信息
    /// </summary>
    public class DrpActivityConfig : EntityTypeConfiguration<DrpActivity>
    {
        public DrpActivityConfig() {
            this.ToTable("drp_activity");
        }
    }
}
