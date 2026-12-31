using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate.JdaResult
{
    /// <summary>
    /// 京东聚合支付订单创建结果
    /// </summary>
    public class JdaPayOrderCreateResult
    {
        /// <summary>
        /// 商户订单号
        /// </summary>
        public string requestNum { get; set; }

        /// <summary>
        /// 银行流水号
        /// </summary>
        public string bankRequestNum { get; set; }

        /// <summary>
        /// 银行响应参数
        /// </summary>
        public BankRequest bankRequest { get; set; }

      
    }

    /// <summary>
    /// 银行响应参数
    /// </summary>
    public class BankRequest 
    {
        /// <summary>
        /// 订单详情扩展字符串
        /// </summary>
        public string PACKAGE { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        public string PAYSIGN { get; set; }

        /// <summary>
        /// SIGNTYPE
        /// </summary>
        public string SIBGTYPE { get; set; }

        /// <summary>
        /// APPID
        /// </summary>
        public string APPID { get; set; }

        /// <summary>
        /// 随机字符串
        /// </summary>
        public string NONCESTR { get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        public string TIMESTAMP { get; set; }

        /// <summary>
        /// 银行流水号
        /// </summary>
        public string OUT_TRADE_NO { get; set; }

        /// <summary>
        /// 京东支付链接
        /// </summary>
        public string PAY_URL { get; set; }

        /// <summary>
        /// 商户编号
        /// </summary>
        public string customerNum { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string ORDERNUM { get; set; }

        /// <summary>
        /// 支付宝订单号
        /// </summary>
        public string TRADENO { get; set; }

        /// <summary>
        /// 是否重定向
        /// </summary>
        public string redirectToPay { get; set; }

        /// <summary>
        /// 银联返回url
        /// </summary>
        public string payUrl { get; set; }

        /// <summary>
        /// 交易返回码
        /// </summary>
        public string tradeCode { get; set; }

        /// <summary>
        /// 交易返回信息
        /// </summary>
        public string tradeInfo { get; set; }

        /// <summary>
        /// 交易状态
        /// </summary>
        public string tradestatus { get; set; }

        /// <summary>
        /// 产品类型
        /// </summary>
        public string productType { get; set; }

        /// <summary>
        ///  跳转收银台地址
        /// </summary>
        public string returnUrl { get; set; }
    }
}
