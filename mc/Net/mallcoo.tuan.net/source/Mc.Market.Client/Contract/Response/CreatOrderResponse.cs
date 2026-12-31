using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Market.Client.Contract
{
    /// <summary>
    /// 下单返回结果
    /// </summary>
    public class CreatOrderResponse
    {
        /// <summary>
        /// 营销活动的订单号
        /// </summary>
        public long MarketingOrderId { get; set; }
        /// <summary>
        /// 本次下单涉及到的活动
        /// </summary>
        public List<CreatOrderResActivityInfo> CreatOrderResActivityInfos { get; set; }
    }

    public class CreatOrderResActivityInfo
    {
        /// <summary>
        /// 营销活动id
        /// </summary>
        public long ActivityId { get; set; }
        /// <summary>
        /// 营销活动类型 
        /// </summary>
        public long ActivityRuleId { get; set; }
    }

}
