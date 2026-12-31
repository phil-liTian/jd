using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.InJoyPay
{
    /// <summary>
    /// 卓悦汇聚合支付执行结果
    /// </summary>
    public class InJoyPayExcuteResult
    {
        /// <summary>
        /// 请求参数信息
        /// </summary>
        public string RequestInfo { get; set; }


        /// <summary>
        /// 返回参数信息
        /// </summary>
        public string ResponseInfo { get; set; }
    }
}
