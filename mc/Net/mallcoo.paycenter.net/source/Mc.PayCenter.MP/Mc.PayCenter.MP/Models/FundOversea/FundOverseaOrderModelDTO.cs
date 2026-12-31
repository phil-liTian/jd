using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.FundOversea;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.FundOversea
{
    /// <summary>
    /// 资金出境列表
    /// </summary>
    public class FundOverseaOrderModelDTO
    {
        /// <summary>
        /// 资金出境单Id
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PaymentOrderId { get; set; }
        /// <summary>
        /// 业务出境订单号
        /// </summary>
        public string FundOverseaOrderNo { get; set; }
        /// <summary>
        /// 业务订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 渠道出境单号
        /// </summary>
        public string ChannelFundOverseaId { get; set; }

        /// <summary>
        /// 支付渠道订单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 出境记录单号
        /// </summary>
        public string FundOverseaRecordId { get; set; }
        public string Currency { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        public long OrderAmount { get; set; }

        /// <summary>
        /// 申请出境金额
        /// </summary>
        public long OverseaAmount { get; set; }
        /// <summary>
        /// 费率
        /// </summary>
        public long Rate { get; set; }
        /// <summary>
        /// 手续费
        /// </summary>
        public long Fee { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int PayChannel { get; set; }

        /// <summary>
        /// 手续费承担方
        /// </summary>
        public string FeeBearDesc { get; set; }

        /// <summary>
        /// 手续费承担方
        /// </summary>
        public string ChargeAccountType { get; set; }
        /// <summary>
        /// 商户号
        /// </summary>
        public string MchNo { get; set; }
        /// <summary>
        /// 手续费承担商户
        /// </summary>
        public string ChargeMchNo { get; set; }
        public DateTime ExchangeRateTime { get; set; }

        /// <summary>
        /// 购汇时间描述
        /// </summary>
        public string ExchangeRateTimeDesc { get; set; }


        /// <summary>
        /// 外币币种类型
        /// </summary>
        public CurrencyType ForeignCurrency { get; set; }

        /// <summary>
        /// 真实出境外币金额
        /// </summary>
        public long ForeignAmount { get; set; }

        /// <summary>
        /// 外币币种
        /// </summary>
        public string ForeignCurrencyDesc { get; set; }
        /// <summary>
        /// 外币面值
        /// </summary>
        public string ForeignCurrencyFaceValueDesc { get; set; }

        /// <summary>
        /// 商品信息
        /// </summary>
        public List<FundOverseaGoodsInfoDTO> GoodsInfoList { get; set; }

        /// <summary>
        /// 卖家信息
        /// </summary>
        public FundOverseaSellerInfoDTO SellerInfo { get; set; }

        /// <summary>
        /// 物流信息
        /// </summary>
        public FundOverseaExpressInfoDTO ExpressInfo { get; set; }

        /// <summary>
        /// 收款人信息
        /// </summary>
        public FundOverseaPayeeInfoDTO PayeeInfo { get; set; }

        /// <summary>
        /// 资金出境状态
        /// </summary>
        public FundOverseaOrderState Status { get; set; }

        /// <summary>
        /// 资金出境状态
        /// </summary>
        public string StatusDesc { get; set; }

        /// <summary>
        /// 出境失败的原因
        /// </summary>
        public string FailReason { get; set; }

        /// <summary>
        /// 出境结果
        /// </summary>
        public string Result { get; set; }
        /// <summary>
        /// 错误描述
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 是否显示错误
        /// </summary>
        public bool IsShowErr { get; set; }


        /// <summary>
        /// 商品名称
        /// </summary>
        public string GoodsName { get; set; }
    }

    public class FundOverseaPayeeInfoDTO
    {
        /// <summary>
        /// 在接入微信支付资金出境服务时，由微信支付分配的收款人识别号
        /// </summary>
        public string PayeeId { get; set; }
    }

    public class FundOverseaExpressInfoDTO
    {
        /// <summary>
        /// 物流单号
        /// </summary>
        public string CourierNumber { get; set; }

        /// <summary>
        /// 物流商名称
        /// </summary>
        public string ExpressCompanyName { get; set; }
    }

    /// <summary>
    /// 商品信息
    /// </summary>
    public class FundOverseaGoodsInfoDTO
    {
        /// <summary>
        /// 商品的名称
        /// </summary>
        public string GoodsName { get; set; }

        /// <summary>
        /// 填写说明：商户自编的分类，可支持最短一级，最长二级的分类。如为二级类目，以/间隔
        /// </summary>
        public string GoodsCategory { get; set; }

        /// <summary>
        /// 商品单价，单位：分
        /// </summary>
        public int GoodsUnitPrice { get; set; }

        /// <summary>
        /// 商品的数量
        /// </summary>
        public int GoodsQuanity { get; set; }
    }

    public class FundOverseaSellerInfoDTO
    {
        /// <summary>
        /// 境外卖家经营主体名称
        /// </summary>
        public string OverseaBusinessName { get; set; }

        /// <summary>
        /// 境外卖家店铺名称
        /// </summary>
        public string OverseaShopName { get; set; }

        /// <summary>
        /// 商户系统内部的卖家ID
        /// </summary>
        public string SellerId { get; set; }
    }
}