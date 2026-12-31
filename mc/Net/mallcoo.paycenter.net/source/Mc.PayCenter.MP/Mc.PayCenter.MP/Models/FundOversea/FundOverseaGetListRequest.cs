using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.FundOversea;
using System;
using System.Collections.Generic;

namespace Mc.PayCenter.MP.Models.FundOversea
{
    public class FundOverseaGetListRequest: PageEntity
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

        /// <summary>
        /// 分页属性
        /// </summary>
        public PageEntity Pager { get; set; }

    }
}