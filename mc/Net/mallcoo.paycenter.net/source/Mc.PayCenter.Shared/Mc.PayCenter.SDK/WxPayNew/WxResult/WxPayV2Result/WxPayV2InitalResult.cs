using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPayNew.WxResult
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class WxPayV2InitalResult<T> 
    {
        /// <summary>
        /// 返回结果
        /// </summary>
        public T RspData { get; set; }

        /// <summary>
        ///请求信息
        /// </summary>
        public string RequestInfo { get; set; }

        /// <summary>
        /// 响应信息
        /// </summary>
        public string ResponseInfo { get; set; }
    }
}
