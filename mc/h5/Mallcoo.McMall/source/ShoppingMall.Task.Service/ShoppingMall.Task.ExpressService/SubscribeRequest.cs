using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.ExpressService
{
    /// <summary>
    /// 订阅请求
    /// </summary>
    public class SubscribeRequest
    {
        /// <summary>
        /// 快递公司代码
        /// </summary>
        public string company { get; set; }
        /// <summary>
        /// 快递单号
        /// </summary>
        public string number { get; set; }
        /// <summary>
        /// 快递起始地
        /// </summary>
        public string from { get; set; }
        /// <summary>
        /// 快递目的地
        /// </summary>
        public string to { get; set; }

        /// <summary>
        /// 100提供的发起方的身份识别标志 注意大小写
        /// </summary>
        public string key { get; set; }
        
        /// <summary>
        /// 参数信息
        /// </summary>
        public Parameter parameters { get; set; }
    }

    /// <summary>
    /// 快递订阅参数 
    /// </summary>
    public class Parameter
    {
        /// <summary>
        /// 回调地址
        /// </summary>
        public string callbackurl { get; set; }

        public Parameter()
        {
            this.callbackurl = "";
        }
    }
}
