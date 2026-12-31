using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace ShoppingMall.ThirdParty.Service.Impl.AllinPay.Request
{
    /// <summary>
    /// 通联支付
    /// </summary>
    public class AllinPayRequest
    {

        /// <summary>
        /// 分配的接口交互用的应用 ID
        /// </summary>
        public string appId { get; set; }

        /// <summary>
        /// 接口名称
        /// </summary>
        public string method { get; set; }

        /// <summary>
        /// 仅支持 JSON
        /// </summary>
        public string format { get; set; } = "JSON";

        /// <summary>
        /// 请求使用的编码格式，utf-8
        /// </summary>
        public string charset { get; set; } = "UTF-8";

        /// <summary>
        /// 生成签名字符串所使用的签名算法类型，目前支持 SHA256WithRSA
        /// </summary>
        //public string signType { get; set; } = "SHA256WithRSA";

        /// <summary>
        /// 请求参数的签名串
        /// </summary>
        public string sign { get; set; }

        /// <summary>
        /// 发送请求的时间，格式"yyyy-MM-dd HH:mm:ss"
        /// </summary>
        public string timestamp { get; set; }

        /// <summary>
        /// 调用的接口版本
        /// </summary>
        public string version { get; set; } = "1.0";

        /// <summary>
        /// 请求参数的集合，最大长度不限，除公共参数外所有请求参数都必须放在这个参数中传递，具体参照各产品快速接入文档
        /// </summary>
        public string bizContent { get; set; }


    }
}
