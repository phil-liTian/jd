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
    /// 分销单所属渠道
    /// </summary>
    public class DrpOrderChannelConfig : EntityTypeConfiguration<DrpOrderChannel>
    {
        public DrpOrderChannelConfig()
        {
            this.ToTable("drp_order_channel");
        }
    }
}
