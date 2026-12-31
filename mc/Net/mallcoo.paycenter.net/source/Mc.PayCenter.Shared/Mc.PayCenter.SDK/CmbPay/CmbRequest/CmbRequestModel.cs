using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CmbPay
{
    /// <summary>
    /// 请求统一参数
    /// </summary>
    public class CmbRequestModel<T> where T : ICmbRequestData, new()
    {
        /// <summary>
        /// 接口版本号,固定为“1.0”
        /// </summary>
        [HttpParam("version")]
        [Newtonsoft.Json.JsonProperty(PropertyName = "version")]
        public string Version { get; set; }

        /// <summary>
        /// 参数编码,固定为“UTF-8”
        /// </summary>
        [HttpParam("charset")]
        [Newtonsoft.Json.JsonProperty(PropertyName = "charset")]
        public string Charset { get; set; }

        /// <summary>
        /// 报文签名,使用支付密钥对reqData内的数据进行签名
        /// </summary>
        [HttpParam("sign")]
        [Newtonsoft.Json.JsonProperty(PropertyName = "sign")]
        public string Sign { get; set; }

        /// <summary>
        /// 签名算法,固定为“SHA-256”
        /// </summary>
        [HttpParam("signType")]
        [Newtonsoft.Json.JsonProperty(PropertyName = "signType")]
        public string SignType { get; set; }

        /// <summary>
        /// 请求数据
        /// </summary>
        [HttpParam("reqData")]
        [Newtonsoft.Json.JsonProperty(PropertyName = "reqData")]
        public T ReqData { get; set; }

        public void AssembleData<TOrder>(CmbPayAccount account, TOrder order)
        {
            ReqData = new T();
            ReqData.AssembleData(account, order);
            this.Version = "1.0";
            this.Charset = "UTF-8";
            this.SignType = "SHA-256";
        }
    }
}
