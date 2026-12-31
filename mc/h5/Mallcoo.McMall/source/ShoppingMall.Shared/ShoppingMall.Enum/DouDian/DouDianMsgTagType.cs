using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.DouDian
{
    /// <summary>
    /// 抖店消息tag枚举
    /// </summary>
    public enum DouDianMsgTagType
    {
        /// <summary>
        /// 无意义 | 0
        /// </summary>
        None = 0,

        #region 订单消息
        /// <summary>
        /// 订单创建消息
        /// </summary>
        doudian_trade_TradeCreate = 100,

        /// <summary>
        /// 订单支付/确认消息
        /// </summary>
        doudian_trade_TradePaid = 101,

        /// <summary>
        /// 卖家发货消息
        /// </summary>
        doudian_trade_TradeSellerShip = 102,

        /// <summary>
        /// 订单交易成功消息
        /// </summary>
        doudian_trade_TradeSuccess = 103,

        /// <summary>
        /// 发货物流信息变更消息
        /// </summary>
        doudian_trade_TradeLogisticsChanged = 104,

        /// <summary>
        /// 买家收货信息变更消息
        /// </summary>
        doudian_trade_TradeAddressChanged = 105,

        /// <summary>
        /// 订单取消消息
        /// </summary>
        doudian_trade_TradeCanceled = 106,

        /// <summary>
        /// 卖家部分发货消息
        /// </summary>
        doudian_trade_TradePartlySellerShip = 108,

        /// <summary>
        /// 订单金额修改消息
        /// </summary>
        doudian_trade_TradeAmountChanged = 109,

        /// <summary>
        /// 订单已支付待处理
        /// </summary>
        doudian_trade_TradePending = 110,

        /// <summary>
        /// 买家收货信息变更申请消息
        /// </summary>
        doudian_trade_TradeAddressChangeApplied = 111,

        /// <summary>
        /// 预约发货消息
        /// </summary>
        doudian_trade_TradeAppointment = 112,

        /// <summary>
        /// 卖家添加备注消息
        /// </summary>
        doudian_trade_TradeMemoModify = 113,

        /// <summary>
        /// 订单发货时效变更
        /// </summary>
        doudian_trade_TradeAppointmentV2 = 126,

        /// <summary>
        /// 订单来源打标消息
        /// </summary>
        doudian_order_orderSourceTag = 140,
        #endregion

        #region 退款消息
        /// <summary>
        /// 买家发起售后申请消息
        /// </summary>
        doudian_refund_RefundCreated = 200,

        /// <summary>
        /// 同意退款消息
        /// </summary>
        doudian_refund_RefundAgreed = 201,

        /// <summary>
        /// 同意退货申请消息
        /// </summary>
        doudian_refund_ReturnApplyAgreed = 202,

        /// <summary>
        /// 买家退货给卖家消息
        /// </summary>
        doudian_refund_BuyerReturnGoods = 203,

        /// <summary>
        /// 拒绝退款消息
        /// </summary>
        doudian_refund_RefundRefused = 204,

        /// <summary>
        /// 拒绝退货申请消息
        /// </summary>
        doudian_refund_ReturnApplyRefused = 205,

        /// <summary>
        /// 退款成功消息
        /// </summary>
        doudian_refund_RefundSuccess = 206,

        /// <summary>
        /// 售后关闭消息
        /// </summary>
        doudian_refund_RefundClosed = 207,

        /// <summary>
        /// 买家修改售后申请消息
        /// </summary>
        doudian_refund_RefundModified = 208,

        /// <summary>
        /// 售后超时时长变更消息
        /// </summary>
        doudian_refund_ExpirationChange = 209,

        /// <summary>
        /// 卖家收到买家换货包裹，确认换货并二次发货消息
        /// </summary>
        doudian_refund_ExchangeComfirmed = 211,

        /// <summary>
        /// 买家发起客服仲裁消息
        /// </summary>
        doudian_refund_ArbitrateApplied = 212,

        /// <summary>
        /// 客服要求商家上传凭证消息
        /// </summary>
        doudian_refund_ArbitrateSubmiting = 213,

        /// <summary>
        /// 商家上传仲裁凭证消息
        /// </summary>
        doudian_refund_ArbitrateSubmited = 214,

        /// <summary>
        /// 买家取消仲裁消息
        /// </summary>
        doudian_refund_ArbitrateCancelled = 215,

        /// <summary>
        /// 客服仲裁结果消息
        /// </summary>
        doudian_refund_ArbitrateAudited = 216,

        /// <summary>
        /// 仲裁客服介入消息
        /// </summary>
        doudian_refund_ArbitrateServiceIntervene = 217,

        /// <summary>
        /// 协商期上传凭证消息
        /// </summary>
        doudian_refund_ArbitrateDiscussUpload = 218,

        /// <summary>
        /// 特殊权益售后消息
        /// </summary>
        doudian_Refund_SpecialRefund = 224,

        /// <summary>
        /// 特殊权益售后退款成功消息
        /// </summary>
        doudian_Refund_SpecialRefundSuccess = 225,
        #endregion

        #region 商品消息
        /// <summary>
        /// 商品变更消息
        /// </summary>
        doudian_product_change = 400,

        /// <summary>
        /// 抖店商品内容变更消息
        /// </summary>
        doudian_product_InfoChange = 417,
        #endregion

        #region 开票消息
        /// <summary>
        /// 用户申请开票消息
        /// </summary>
        doudian_invoice_InvoiceApply = 139,

        /// <summary>
        /// 发票可冲红消息事件
        /// </summary>
        doudian_invoice_invoiceDetailInvalid = 900,
        #endregion
    }
}
