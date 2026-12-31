using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 微信商圈收付通扩展信息
    /// </summary>
    public class WxBusinessCirclePayExtend
    {
        /// <summary>
        /// 电商平台账号Id
        /// </summary>
        public long PlatformAccountID { get; set; }

        /// <summary>
        /// 手续费类型
        /// </summary>
        public ShopChargeType ChargeType { get; set; }

        /// <summary>
        /// 商户手续费费率（千分比）
        /// </summary>
        public double ShopChargeRate { get; set; }

    }
}
