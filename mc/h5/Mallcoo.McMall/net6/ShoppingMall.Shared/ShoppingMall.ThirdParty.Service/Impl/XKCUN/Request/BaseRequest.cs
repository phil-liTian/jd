using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;


namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Request
{

    /// <summary>
    /// 惠本地 （享库存）接口基础参数
    /// </summary>
    public class BaseRequest
    {

        /// <summary>
        /// 接口标识
        /// </summary>
        public string appid { get; set; }

        /// <summary>
        /// 接口标识
        /// </summary>
        public string appsecret { get; set; }

        /// <summary>
        /// 时间戳（单位时间戳，秒）（RSA签名方式不需要传，为生成签名参数）
        /// </summary>
        public string timestamp { get; set; }

        /// <summary>
        /// 签名 （RSA签名方式不需要传，为生成签名参数）
        /// </summary>
        public string sign { get; set; }

        /// <summary>
        /// 来源 固定为 JingDongKeJi
        /// </summary>
        public string sourceType { get; set; }

    
    }
}
