using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleRequest
{
    /// <summary>
    /// 请求分账回退参数
    /// </summary>
    public class SharingOrderReturnRequest
    {
        /// <summary>
        /// 分账出资的电商平台二级商户
        /// </summary>
        public string sub_mchid { get; set; }
        /// <summary>
        /// 微信分账单号，和商户系统内部的分账单号二选一
        /// </summary>
        public string order_id { get; set; }
        /// <summary>
        /// 商户系统内部的分账单号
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
        /// 回退的金额，单位为分，只能为整数，不能超过原始分账单分出给该接收方的金额。 
        /// </summary>
        public int amount { get; set; }
        /// <summary>
        /// 回退描述
        /// </summary>
        public string description { get; set; }
    }
}
