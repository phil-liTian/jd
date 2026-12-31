using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleResult
{
    /// <summary>
    /// 分账回退查询结果
    /// </summary>
    public class SharingOrderReturnQueryResult : WxBusinessCirclePayBaseResult
    {
        /// <summary>
        /// 分账回退的接收商户，对应原分账出资的电商平台二级商户
        /// </summary>
        public string sub_mchid { get; set; }
        /// <summary>
        /// 微信分账单号
        /// </summary>
        public string order_id { get; set; }
        /// <summary>
        /// 商户分账单号
        /// </summary>
        public string out_order_no { get; set; }
        /// <summary>
        /// 商户回退单号
        /// </summary>
        public string out_return_no { get; set; }
        /// <summary>
        /// 回退商户号
        /// </summary>
        public string return_mchid { get; set; }
        /// <summary>
        /// 回退金额
        /// </summary>
        public long amount { get; set; }
        /// <summary>
        /// 微信回退单号
        /// </summary>
        public string return_no { get; set; }
        /// <summary>
        /// 回退结果
        /// </summary>
        public string result { get; set; }
        /// <summary>
        /// 失败原因
        /// </summary>
        public string fail_reason { get; set; }
        /// <summary>
        /// 完成时间
        /// </summary>
        public string finish_time { get; set; }
    }
}
