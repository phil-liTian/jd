using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.TiktokApplet.Request
{
    /// <summary>
    /// 抖音通知接口基类
    /// </summary>
    public class TiktokNotifyBaseRequest:BaseRequest
    {
        /// <summary>
        /// 通过Request.Body 中获取参数字符串
        /// </summary>
        public string HttpBody { get; set; }
    }
}
