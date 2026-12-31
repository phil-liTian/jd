using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CcbPay
{
    /// <summary>
    /// 
    /// </summary>
    public class CCBMinUnifiedRequest
    {
        /// <summary>
        /// 商户代码
        /// </summary>
        [HttpParam("MERCHANTID")]
        [JsonProperty("MERCHANTID")]
        public string MERCHANTID { get; set; }
        /// <summary>
        /// 商户柜台代码
        /// </summary>
        [HttpParam("POSID")]
        [JsonProperty("POSID")]
        public string POSID { get; set; }
        /// <summary>
        /// 商品信息列表
        /// </summary>
        [HttpParam("BRANCHID")]
        [JsonProperty("BRANCHID")]
        public string BRANCHID { get; set; }
        /// <summary>
        /// 订单号，最长 30 位
        /// </summary>
        [HttpParam("ORDERID")]
        [JsonProperty("ORDERID")]
        public string ORDERID { get; set; }
        /// <summary>
        /// 付款金额
        /// </summary>
        [HttpParam("PAYMENT")]
        [JsonProperty("PAYMENT")]
        public decimal PAYMENT { get; set; }

        /// <summary>
        /// 币种，01
        /// </summary>
        [HttpParam("CURCODE")]
        [JsonProperty("CURCODE")]
        public string CURCODE { get; set; }
        /// <summary>
        /// 交易码，530590
        /// </summary>
        [HttpParam("TXCODE")]
        [JsonProperty("TXCODE")]
        public string TXCODE { get; set; }
        /// <summary>
        /// 备注 1
        /// </summary>
        [HttpParam("REMARK1")]
        [JsonProperty("REMARK1")]
        public string REMARK1 { get; set; }
        /// <summary>
        /// 备注 2
        /// </summary>
        [HttpParam("REMARK2")]
        [JsonProperty("REMARK2")]
        public string REMARK2 { get; set; }
        /// <summary>
        /// 接口类型
        /// </summary>
        [HttpParam("TYPE")]
        [JsonProperty("TYPE")]
        public string InterfaceType { get; set; }


        /// <summary>
        /// 网关类型,默认送 0
        /// </summary>
        [HttpParam("GATEWAY")]
        [JsonProperty("GATEWAY")]
        public string GATEWAY { get; set; }
        /// <summary>
        /// 客户端 IP
        /// </summary>
        [HttpParam("CLIENTIP")]
        [JsonProperty("CLIENTIP")]
        public string CLIENTIP { get; set; }
        /// <summary>
        /// 客户注册信息,escape 编码
        /// </summary>
        [HttpParam("REGINFO")]
        [JsonProperty("REGINFO")]
        public string REGINFO { get; set; }
        /// <summary>
        /// 商品信息，escape 编码
        /// </summary>
        [HttpParam("PROINFO")]
        [JsonProperty("PROINFO")]
        public string PROINFO { get; set; }
        /// <summary>
        ///商户 URL
        /// </summary>
        [HttpParam("REFERER")]
        [JsonProperty("REFERER")]
        public string REFERER { get; set; }
        /// <summary>
        /// 交易类型，JSAPI-- 公 众 号 支 付 、MINIPRO--小程序
        /// </summary>
        [HttpParam("TRADE_TYPE")]
        [JsonProperty("TRADE_TYPE")]
        public string TRADE_TYPE { get; set; }

        /// <summary>
        /// 小程序/公众号的 APPID
        /// </summary>
        [HttpParam("SUB_APPID")]
        [JsonProperty("SUB_APPID")]
        public string SUB_APPID { get; set; }
        /// <summary>
        /// 用户子标识
        /// </summary>
        [HttpParam("SUB_OPENID")]
        [JsonProperty("SUB_OPENID")]
        public string SUB_OPENID { get; set; }
        ///// <summary>
        ///// 公钥后 30 位
        ///// </summary>
        //[HttpParam("PUB")]
        //[JsonProperty("PUB")]
        //public string PUB { get; set; }
        ///// <summary>
        ///// 订单超时时间
        ///// </summary>
        //[JsonProperty("TIMEOUT")]
        //public string TIMEOUT { get; set; }


        /// <summary>
        /// MAC 校验域
        /// </summary>
        [HttpParam("MAC", false)]
        [JsonProperty("MAC")]
        public string MAC { get; set; }




        public CCBMinUnifiedRequest(PaymentOrder order, CCBWxPayAccount account)
        {
            CURCODE = "01";
            TXCODE = "530590";
            InterfaceType = "1";
            GATEWAY = "0";
            //CLIENTIP= "127.0.0.1";
            CLIENTIP = "";
            TRADE_TYPE = "MINIPRO";

            MERCHANTID = account.MerChantId;
            POSID = account.PosID;
            BRANCHID = account.BankChId;

            ORDERID = order.Id;
            PAYMENT = order.Amount;
            REMARK1 = account.Version.ToString();
            REMARK2 = "";
            //PUB = account.PubKey.Substring(account.PubKey.Length - 30, 30);
            SUB_APPID = account.AppId;
            //PROINFO= Microsoft.JScript.GlobalObject.escape(order.Body);
            PROINFO = "";
            //REGINFO= Microsoft.JScript.GlobalObject.escape(order.);
            //TIMEOUT = order.ExpireTime.ToString("yyyyMMddHHmmss");
            REGINFO = "";
            REFERER = "";
            MAC = "";
        }
    }
}
