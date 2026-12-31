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
    /// 电商订单支付用户信息（仅分销使用）
    /// </summary>
    public class DrpShopPayConfig : EntityTypeConfiguration<DrpShopPay>
    {
        public DrpShopPayConfig()
        {
            this.ToTable("drp_shop_pay");
        }

    }
}
