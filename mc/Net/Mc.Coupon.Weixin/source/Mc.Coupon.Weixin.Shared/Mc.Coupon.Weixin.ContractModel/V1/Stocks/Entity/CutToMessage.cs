using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.ContractModel.V1.Stocks
{
    /// <summary>
    /// 单品优惠信息
    /// </summary>
    public class CutToMessage
    {
        /// <summary>
        /// 单品最高优惠价格，单位分
        /// </summary>
        public long single_price_max { get; set; }
        /// <summary>
        /// 减至后单价，单位分
        /// </summary>
        public long cut_to_price { get; set; }
    }
}
