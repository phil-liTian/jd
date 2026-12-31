using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CommonPay
{
    public class ChannelOrderExtend
    {
        /// <summary>
        /// 停车地点
        /// </summary>
        public string ParkPlace { get; set; }
        /// <summary>
        /// 缴费时长
        /// </summary>
        public int ChargingTime { get; set; }

        /// <summary>
        /// 车场停车费唯一ID，线下停车场Id，如果外部支付渠道需要传入此字段可以传入
        /// </summary>
        public string FeeID { get; set; }

        /// <summary>
        /// 缴费后可停留时长（分钟），如果外部支付渠道需要传入此字段可以传入
        /// </summary>
        public int DelayTime { get; set; }

    }
}
