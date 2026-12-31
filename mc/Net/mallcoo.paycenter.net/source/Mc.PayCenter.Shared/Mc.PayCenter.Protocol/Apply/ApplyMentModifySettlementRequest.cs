using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol.Apply
{
    /// <summary>
    /// 进件修改结算信息请求体
    /// </summary>
    public class ApplyMentModifySettlementRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int channel { get; set; }
       /// <summary>
       /// 请求参数
       /// </summary>
        public string  Body { get; set; }
    }
}
