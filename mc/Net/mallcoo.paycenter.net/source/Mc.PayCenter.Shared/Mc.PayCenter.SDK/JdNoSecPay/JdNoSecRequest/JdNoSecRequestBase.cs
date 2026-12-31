using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdNoSecPay
{
    public class JdNoSecRequestModel<T> where T: IJdRequestData,new()
    {
        /// <summary>
        /// 商户会员号
        /// </summary>
        [HttpParam("merId")]
        [JsonProperty("merId")]
        public string MerId { get; set; }

        /// <summary>
        /// 会员类型
        /// </summary>
        [HttpParam("merType")]
        [JsonProperty("merType")]
        public string MerType { get; set; }

        /// <summary>
        /// 请求唯一标识
        /// </summary>
        [HttpParam("reqId")]
        [JsonProperty("reqId")]
        public string ReqId { get; set; }

        /// <summary>
        /// 请求时间，格式： yyyyMMddHHmmss
        /// </summary>
        [HttpParam("reqTime")]
        [JsonProperty("reqTime")]
        public string ReqTime { get; set; }

        /// <summary>
        /// 字符集
        /// </summary>
        [HttpParam("charset")]
        [JsonProperty("charset")]
        public string Charset { get; set; }

        /// <summary>
        /// 数据类型
        /// </summary>
        [HttpParam("formatType")]
        [JsonProperty("formatType")]
        public string FormatType { get; set; }

        /// <summary>
        /// 签名类型
        /// </summary>
        [HttpParam("signType")]
        [JsonProperty("signType")]
        public string SignType { get; set; }

        /// <summary>
        /// 签名数据
        /// </summary>
        [JsonProperty("sign")]
        public string Sign { get; set; }

        /// <summary>
        /// 加密类型
        /// </summary>
        [HttpParam("encType")]
        [JsonProperty("encType")]
        public string EncType { get; set; }
        /// <summary>
        /// 加密数据
        /// </summary>
        [HttpParam("encData")]
        [JsonProperty("encData")]
        public string EncData { get; set; }

        /// <summary>
        /// 请求数据
        /// </summary>
        public T ReqData { get; set; }

        /// <summary>
        /// 收集数据
        /// </summary>
        /// <typeparam name="TOrder"></typeparam>
        /// <param name="account"></param>
        /// <param name="order"></param>
        public void AssembleData<TOrder>(JdNoSecPayAccount account, TOrder order)
        {

            ReqData = new T();
            ReqData.AssembleData(account, order);
            var now = System.DateTime.Now;
            SignType = "SHA-256";
            EncType = "AP7";
            Charset = "UTF-8";
            FormatType = "JSON";
            MerType = "CCC";
            string formatter1 = now.ToString("yyyyMMdd", DateTimeFormatInfo.InvariantInfo);
            string formatter2 = now.ToString("HHmmss", DateTimeFormatInfo.InvariantInfo);
            ReqTime = formatter1 + "T" + formatter2;
            MerId = account.MerId;
            ReqId = JdNoSecDataBuilder.CreateRandomCode(20);
        }


        //public JdNoSecRequestModel(PaymentOrder order,JdNoSecPayAccount account)
        //{
        //    var now = System.DateTime.Now;
        //    SignType = "SHA-256";
        //    EncType = "AP7";
        //    Charset = "UTF-8";
        //    FormatType = "JSON";
        //    MerType = "CCC";
        //    string formatter1 = now.ToString("yyyyMMdd", DateTimeFormatInfo.InvariantInfo);
        //    string formatter2 = now.ToString("HHmmss", DateTimeFormatInfo.InvariantInfo);
        //    ReqTime = formatter1 + "T" + formatter2;
        //    MerId = account.MerId;
        //    ReqId = order.Id;
        //}

    }
}
