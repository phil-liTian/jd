using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPayNew.WxResult
{
    public class CombineOrderUnifiedResult : WxPayNewBaseResult
    {
        /// <summary>
        /// 预支付ID
        /// </summary>
        public string prepay_id { get; set; }
    }
}
