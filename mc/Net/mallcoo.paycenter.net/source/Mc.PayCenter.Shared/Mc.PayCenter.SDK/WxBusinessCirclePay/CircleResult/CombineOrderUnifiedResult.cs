using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCirclePay.CircleResult
{
    public class CombineOrderUnifiedResult : WxBusinessCirclePayBaseResult
    {
        /// <summary>
        /// 预支付ID
        /// </summary>
        public string prepay_id { get; set; }
    }
}
