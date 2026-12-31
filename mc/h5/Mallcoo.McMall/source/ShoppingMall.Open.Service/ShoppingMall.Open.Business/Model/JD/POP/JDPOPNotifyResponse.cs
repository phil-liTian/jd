using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Model.JD
{
    /// <summary>
    /// 京东POP 消息通知接口出参
    /// </summary>
    public class JDPOPNotifyResponse
    {
        /// <summary>
        /// 返回码 0/其他 0成功 其他失败
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 返回说明
        /// </summary>
        public string message { get; set; }

        public JDPOPNotifyResponse()
        {
            code = "0";
            message = "success";
        }
    }
}
