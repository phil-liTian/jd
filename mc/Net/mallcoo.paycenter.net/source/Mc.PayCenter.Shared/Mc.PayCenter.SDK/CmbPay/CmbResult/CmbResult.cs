using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CmbPay
{
    /// <summary>
    /// 招行影响结构基类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class CmbResult<T>
    {
        /// <summary>
        /// 接口版本号,固定为”1.0”
        /// </summary>
        [HttpParam("version")]
        public string version { get; set; }

        /// <summary>
        /// 	参数编码,固定为UTF-8
        /// </summary>
        [HttpParam("charset")]
        public string charset { get; set; }

        /// <summary>
        /// 	报文签名,使用商户支付密钥对rspData内的数据进行验签
        /// </summary>
        [HttpParam("sign")]
        public string sign { get; set; }

        /// <summary>
        /// 签名算法,固定为”SHA-256”
        /// </summary>
        [HttpParam("signType")]
        public string signType { get; set; }

        /// <summary>
        /// 应答数据
        /// </summary>
        [HttpParam("rspData")]
        public T rspData { get; set; }

    }
}
