using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MQ
{
    /// <summary>
    /// 券作废消息通知
    /// </summary>
    public class MQCouponInvalidNotifyModel : MQCouponNotify
    {
        /// <summary>
        /// 作废时间
        /// </summary>
        public DateTime InvalidTime { get; set; }

    }
}
