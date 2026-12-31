using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ShoppingMall.Open.Business.Model.JD
{
    /// <summary>
    /// 京东融合收银台 支付回调参数
    /// </summary>
    [DataContract]
    public class JDMiniPayNotifyModel
    {
        /// <summary>
        /// 银行单号
        /// </summary>
        [DataMember(Name = "bankOrderNo")]
        public string BankOrderNo { get; set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        [DataMember(Name = "payId")]
        public string PayId { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        [DataMember(Name = "payMoney")]
        public decimal PayMoney { get; set; }

        /// <summary>
        /// 机构号
        /// </summary>
        [DataMember(Name = "agencyCode")]
        public string AgencyCode { get; set; }

        /// <summary>
        /// 银行编码
        /// </summary>
        [DataMember(Name = "bankCode")]
        public string BankCode { get; set; }

        /// <summary>
        /// 卡ID
        /// </summary>
        [DataMember(Name = "cardId")]
        public string CardId { get; set; }

        /// <summary>
        /// 卡类型
        /// </summary>
        [DataMember(Name = "cardType")]
        public string CardType { get; set; }

        /// <summary>
        /// 接口类型
        /// </summary>
        [DataMember(Name = "interfaceType")]
        public string InterfaceType { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        [DataMember(Name = "merchantNo")]
        public string MerchantNo { get; set; }

        /// <summary>
        /// 分期数
        /// </summary>
        [DataMember(Name = "instalmentNum")]
        public string InstalmentNum { get; set; }

        /// <summary>
        /// 汇款识别码
        /// </summary>
        [DataMember(Name = "remitCode")]
        public string RemitCode { get; set; }

        /// <summary>
        /// 请求交易流水
        /// </summary>
        [DataMember(Name = "reqTradeSeq")]
        public string ReqTradeSeq { get; set; }

        /// <summary>
        /// 交易成功实践
        /// </summary>
        [DataMember(Name = "tradeSuccessTime")]
        public string TradeSuccessTime { get; set; }

        /// <summary>
        /// 授权码
        /// </summary>
        [DataMember(Name = "authCode")]
        public string AuthCode { get; set; }

        /// <summary>
        /// 平台流水
        /// </summary>
        [DataMember(Name = "platDealId")]
        public string PlatDealId { get; set; }

        /// <summary>
        /// 银行流水
        /// </summary>
        [DataMember(Name = "bankDealId")]
        public string BankDealId { get; set; }

        /// <summary>
        /// 不知道啥意思 文档中没有给出
        /// </summary>
        [DataMember(Name = "isCheckAccount")]
        public string IsCheckAccount { get; set; }

        /// <summary>
        /// 不知道啥意思 文档中没有给出
        /// </summary>
        [DataMember(Name = "checkAccountTime")]
        public string CheckAccountTime { get; set; }

        /// <summary>
        /// 外部虚拟资金类型
        /// </summary>
        [DataMember(Name = "extVirtualCurrency")]
        public string ExtVirtualCurrency { get; set; }

        /// <summary>
        /// 外部虚拟资金金额
        /// </summary>
        [DataMember(Name = "extVirtualCurrency")]
        public decimal ExtVirtualAmount { get; set; }

        /// <summary>
        /// 币种
        /// </summary>
        [DataMember(Name = "currency")]
        public string Currency { get; set; }

        /// <summary>
        /// 交易手续费（实际
        /// </summary>
        [DataMember(Name = "tradeFee")]
        public decimal TradeFee { get; set; }

        /// <summary>
        /// 交易手续费（实际）
        /// </summary>
        [DataMember(Name = "tradeFeeRate")]
        public decimal TradeFeeRate { get; set; }

        /// <summary>
        /// 支付人（机构端用户账号）
        /// </summary>
        [DataMember(Name = "payerNo")]
        public string PayerNo { get; set; }

        /// <summary>
        /// pin
        /// </summary>
        [DataMember(Name = "pin")]
        public string Pin { get; set; }

        /// <summary>
        /// 外部订单号(orderId)
        /// </summary>
        [DataMember(Name = "outBizNo")]
        public string OutBizNo { get; set; }

        /// <summary>
        /// 支付枚举
        /// </summary>
        [DataMember(Name = "payEnum")]
        public string PayEnum { get; set; }

        /// <summary>
        /// 商品类型
        /// </summary>
        [DataMember(Name = "goodsType")]
        public string GoodsType { get; set; }

        /// <summary>
        /// 来源类型
        /// </summary>
        [DataMember(Name = "sourceType")]
        public string SourceType { get; set; }

        /// <summary>
        /// 扩展参数
        /// </summary>
        [DataMember(Name = "extParam")]
        public Dictionary<string,string> ExtParam { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [DataMember(Name = "createTime")]
        public string CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [DataMember(Name = "updateTime")]
        public string UpdateTime { get; set; }

        /// <summary>
        /// 支付类型
        /// </summary>
        [DataMember(Name = "payType")]
        public string PayType { get; set; }

        /// <summary>
        /// 支付属性
        /// </summary>
        [DataMember(Name = "payOrderAttr")]
        public string PayOrderAttr { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        [DataMember(Name = "payTime")]
        public string PayTime { get; set; }

        /// <summary>
        /// 银行中文名称
        /// </summary>
        [DataMember(Name = "bankName")]
        public string BankName { get; set; }
    }
}
