using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.JDVOP
{
    /// <summary>
    /// JDVOP消息类型枚举
    /// </summary>
    public enum JDVOPMsgType
    {
        /// <summary>
        /// 订单拆分消息 | 1
        /// </summary>
        OrderSplit = 1,

        /// <summary>
        /// 商品价格变更 | 2
        /// </summary>
        ProductPriceChange = 2,

        /// <summary>
        /// 商品上下架变更消息 | 4
        /// </summary>
        ProductSaleStatusChange = 4,

        /// <summary>
        /// 订单妥投消息 | 5
        /// </summary>
        OrderDeliveredOK = 5,

        /// <summary>
        /// 商品池内商品添加、删除消息
        /// </summary>
        ProductPoolsAddOrDelProduct = 6,

        /// <summary>
        /// 订单取消消息 | 10
        /// </summary>
        OrderCancel = 10,

        /// <summary>
        /// 发票开票进度消息 | 11
        /// </summary>
        InvoiceMakeRate = 11,

        /// <summary>
        /// 配送单生成成功消息 | 12
        /// </summary>
        DeliverOrderCreateOK = 12,

        /// <summary>
        /// 支付失败消息 | 14
        /// </summary>
        PayFail = 14,

        /// <summary>
        /// 7天未支付取消消息/未确认取消消息 | 15
        /// </summary>
        TimeOutCancel = 15,

        /// <summary>
        /// 商品信息变更 | 16
        /// </summary>
        ProductInfoChange = 16,

        /// <summary>
        /// 赠品促销变更消息 | 17
        /// </summary>
        ProductPromotionChange = 17,

        /// <summary>
        /// 订单等待确认收货消息 | 18
        /// </summary>
        OrderWaitForConfirmReceipt = 18,

        /// <summary>
        /// 订单配送退货消息 | 23
        /// </summary>
        OrderDeliveryReturn = 23,

        /// <summary>
        /// 新订单消息 | 25
        /// </summary>
        NewOrder = 25,

        /// <summary>
        /// 预定订单消息 | 26
        /// </summary>
        ReserveOrder = 26,

        /// <summary>
        /// 订单完成消息 | 31
        /// </summary>
        OrderComplete = 31,

        /// <summary>
        /// 商品池添加、删除消息 | 48
        /// </summary>
        ProductPoolsAddOrDel = 48,

        /// <summary>
        /// 京东地址变更消息 | 50
        /// </summary>
        JDAddressChange = 50,

        /// <summary>
        /// 商品税率变更消息（目前未涵盖全部商品） | 100
        /// </summary>
        ProductTaxRateChange = 100,

        /// <summary>
        /// 申请单环节变更消息 | 104
        /// </summary>
        RequestNoteStepChange = 104,

        /// <summary>
        /// 订单维度售后完成消息 | 105
        /// </summary>
        OrderDimensionAfterSale = 105,

        /// <summary>
        /// 退款完成 | 109
        /// </summary>
        RefundComplete = 109,

        /// <summary>
        /// 申请单维度售后退款完成消息 | 119
        /// </summary>
        RequestNoteRefundComplete = 119,
    }
}
