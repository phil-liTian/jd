using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.FundOversea;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.FundOversea
{
    /// <summary>
    /// 可出境订单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FundOverseaPayOrder : IEntity<string>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 业务出境订单号
        /// </summary>
        public string FundOverseaOrderNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 支付中心商户Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 业务
        /// </summary>
        public int PayTarget { get; set; }

        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PaymentOrderId { get; set; }
        /// <summary>
        /// 订单金额
        /// </summary>
        public long OrderAmount { get; set; }

        /// <summary>
        /// 申请出境金额
        /// </summary>
        public long OverseaAmount { get; set; }
        /// <summary>
        /// 业务订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 支付渠道订单号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 渠道出境单号
        /// </summary>
        public string ChannelFundOverseaId { get; set; }

        /// <summary>
        /// 出境记录单号
        /// </summary>
        public string FundOverseaRecordId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int PayChannel { get; set; }

        /// <summary>
        /// 外币币种
        /// </summary>
        public CurrencyType ForeignCurrency { get; set; }
        /// <summary>
        /// 真实出境外币金额
        /// </summary>
        public long ForeignAmount { get; set; }
        /// <summary>
        /// 真实出境人民币金额
        /// </summary>
        public long DepartureAmount { get; set; }
        /// <summary>
        /// 汇率
        /// </summary>
        public long Rate { get; set; }

        /// <summary>
        /// 手续费人民币金额
        /// </summary>
        public long Fee { get; set; }

        /// <summary>
        /// 手续费承担方
        /// </summary>
        public string ChargeAccountType { get; set; }
        /// <summary>
        /// 手续费承担商户
        /// </summary>
        public string ChargeMchNo { get; set; }

        /// <summary>
        /// 资金出境状态
        /// </summary>
        public FundOverseaOrderState Status { get; set; }
        /// <summary>
        /// 商品信息
        /// </summary>
        public List<FundOverseaGoodsInfo> GoodsInfoList { get; set; }

        /// <summary>
        /// 卖家信息
        /// </summary>
        public FundOverseaSellerInfo SellerInfo { get; set; }

        /// <summary>
        /// 物流信息
        /// </summary>
        public FundOverseaExpressInfo ExpressInfo { get; set; }

        /// <summary>
        /// 收款人信息
        /// </summary>
        public FundOverseaPayeeInfo PayeeInfo { get; set; }
        /// <summary>
        /// 完结分账状态
        /// </summary>
        public SharingStatus FinishSharingStatus { get; set; }
        /// <summary>
        /// 购汇时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExchangeRateTime { get; set; }
        /// <summary>
        ///订单支付完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime PayTime { get; set; }
        /// <summary>
        /// 完结分账时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FinishSharingTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 变更时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 退款过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime RefundExpireTime { get; set; }
        /// <summary>
        /// 出境失败的原因
        /// </summary>
        public string FailReason { get; set; }
        /// <summary>
        /// 出境结果
        /// </summary>
        public string Result { get; set; }


        #region 这边添加非数据库中的字段，便于导出使用
        [BsonIgnore]
        public DateTime? ExchangeStartRateTime { get; set; }

        [BsonIgnore]
        public DateTime? ExchangeEndRateTime { get; set; }

        #endregion

    }


    /// <summary>
    /// 商品信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FundOverseaGoodsInfo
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

    /// <summary>
    /// 卖家信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FundOverseaSellerInfo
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

    /// <summary>
    /// 物流信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FundOverseaExpressInfo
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
    /// 收款人信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FundOverseaPayeeInfo
    {
        /// <summary>
        /// 在接入微信支付资金出境服务时，由微信支付分配的收款人识别号
        /// </summary>
        public string PayeeId { get; set; }
    }
}
