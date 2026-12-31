using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.CcbPay
{
    public class CCBMinPayResponse
    {
        /// <summary>
        /// 回状态码 此字段是通信标识，表示通信成功
        /// </summary>
        public bool SUCCESS { get; set; }

        /// <summary>
        ///错误信息，错误码 000000 表示交易成功，非 000000 表示交
        /// </summary>
        public string ERRCODE { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string ERRMSG { get; set; }

        /// <summary>
        ///交易码
        /// </summary>
        public string TXCODE { get; set; }
        /// <summary>
        /// 微信分配的 APPID
        /// </summary>
        public string appId { get; set; }

        /// <summary>
        ///时间戳
        /// </summary>
        public string timeStamp { get; set; }

        /// <summary>
        /// 随机串
        /// </summary>
        public string nonceStr { get; set; }

        /// <summary>
        ///数据包
        /// </summary>
        public string package { get; set; }


        /// <summary>
        /// 签名方式 
        /// </summary>
        public string signType { get; set; }

        /// <summary>
        ///签名数据
        /// </summary>
        public string paySign { get; set; }


        /// <summary>
        ///子商户的商户号
        /// </summary>
        public string partnerid { get; set; }

        /// <summary>
        ///预支付交易会话 ID
        /// </summary>
        public string prepayid { get; set; }

        /// <summary>
        ///微信 H5 支付中间页
        /// </summary>
        public string mweb_url { get; set; }
    }
}
