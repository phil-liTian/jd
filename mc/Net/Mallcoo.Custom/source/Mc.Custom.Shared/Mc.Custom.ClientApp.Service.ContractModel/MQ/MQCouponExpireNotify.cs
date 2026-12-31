using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MQ
{
    /// <summary>
    /// 券过期通知
    /// </summary>
    public class MQCouponExpireNotifyModel : MQCouponNotify
    {
        /// <summary>
        /// 券ID【冗余，兼容老玩法】
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }
    }
}
