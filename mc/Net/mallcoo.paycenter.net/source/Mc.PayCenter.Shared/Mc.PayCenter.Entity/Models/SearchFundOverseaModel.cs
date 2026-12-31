using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.FundOversea;
using System;
using System.Collections.Generic;

namespace Mc.PayCenter.Entity.Models
{
    public class SearchFundOverseaModel
    {
        /// <summary>
        /// 支付中心出境单号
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
        /// 支付渠道订单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 出境记录单号
        /// </summary>
        public string FundOverseaRecordId { get; set; }
        /// <summary>
        /// 渠道出境单号
        /// </summary>
        public string ChannelFundOverseaId { get; set; }
        /// <summary>
        /// 外币币种
        /// </summary>
        public CurrencyType ForeignCurrency { get; set; }
        /// <summary>
        /// 手续费承担商户
        /// </summary>
        public string ChargeMchNo { get; set; }

        /// <summary>
        /// 境内商户号商户
        /// </summary>
        public string MchNo { get; set; }
        /// <summary>
        /// 购汇开始时间
        /// </summary>
        public DateTime? ExchangeStartRateTime { get; set; }
        /// <summary>
        /// 购汇结束时间
        /// </summary>
        public DateTime? ExchangeEndRateTime { get; set; }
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
        /// 查询资金出境状态
        /// </summary>
        public QueryFundOverSeaStatus QueryStatus { get; set; }

        /// <summary>
        /// 出境失败的原因
        /// </summary>
        public string FailReason { get; set; }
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
