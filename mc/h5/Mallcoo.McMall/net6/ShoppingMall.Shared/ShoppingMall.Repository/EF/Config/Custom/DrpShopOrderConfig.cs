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
    /// 分销单与电商订单关系表
    /// </summary>
    public class DrpShopOrderConfig : EntityTypeConfiguration<DrpShopOrder>
    {
       
        public DrpShopOrderConfig()
        {
            this.ToTable("drp_shop_order");
        }
    }
}
