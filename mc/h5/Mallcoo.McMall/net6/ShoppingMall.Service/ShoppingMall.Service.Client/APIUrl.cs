using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Client
{
    internal class APIUrl
    {
        /// <summary>
        /// 积分商城 - 点火
        /// </summary>
        internal const string TestInvoke = "test/invoke";

        /// <summary>
        /// 积分商城 - 获取‘交易完成’的订单信息 - 提供给定制专用接口
        /// </summary>
        internal const string Shopping_Order_GetCompletedOrders = "Order/GetCompletedOrders";

        /// <summary>
        ///  积分商城 - 批量获取订单信息 - 提供给定制专用接口
        /// </summary>
        internal const string Shopping_Order_GetOrderInfoBatch = "Order/GetOrderInfoBatch";

        /// <summary>
        ///  积分商城 - 批量查询退款单信息 - 提供给定制专用接口
        /// </summary>
        internal const string Shopping_ReturnOrder_GetReturnOrderBatch = "ReturnOrder/GetReturnOrderBatch";

        #region 物流相关
        /// <summary>
        /// 获取所有的快递公司
        /// </summary>
        internal const string Shopping_Express_GetExpressCompony = "Express/GetExpressCompony";

        /// <summary>
        /// 获取运单号物流信息
        /// </summary>
        internal const string Shopping_Express_GetExpressFollows = "Express/GetExpressFollows";

        /// <summary>
        /// 提交物流单号信息
        /// </summary>
        internal const string Shopping_Express_SaveExpresses = "Express/SaveExpresses";

        /// <summary>
        /// 自动识别物流号
        /// </summary>
        internal const string Shopping_Express_AutoNumber = "Express/AutoNumber";
        #endregion

        /// <summary>
        /// 退款完成回调 - 需要签名
        /// </summary>
        internal const string Shopping_Notify_RefundNotifySigned = "Notify/RefundNotifySigned";

        /// <summary>
        /// 自动退款 - 需要签名
        /// </summary>
        internal const string Shopping_ReturnOrder_AutoRefundSigned = "ReturnOrder/AutoRefund";

        /// <summary>
        /// 批量自动退款 - 需要签名
        /// </summary>
        internal const string Shopping_ReturnOrder_AutoRefundBatch = "ReturnOrder/AutoRefundBatch";

        /// <summary>
        /// 自动退款（适用于已有退款单时，去创建支付单及做后续流程处理），需要签名
        /// </summary>
        internal const string Shopping_ReturnOrder_AutoRefundPaySigned = "ReturnOrder/AutoRefundPay";

        /// <summary>
        /// 创建退款单（适用于申请退款动作，不包含退款成功动作），需要签名
        /// </summary>
        internal const string Shopping_ReturnOrder_AddRefundOrderSigned = "ReturnOrder/AddRefundOrder";

        /// <summary>
        /// 驳回退款单（适用于申请退款后的审核驳回），需要签名
        /// </summary>
        internal const string Shopping_ReturnOrder_RefundOrderRejectSigned = "ReturnOrder/RefundOrderReject";

        #region 库存投放
        /// <summary>
        /// 库存投放
        /// </summary>
        internal const string PutInProduct_Put = "PutInProduct/PutInProductStock";

        /// <summary>
        /// 获取库存投放记录
        /// </summary>
        internal const string PutInProduct_Get = "PutInProduct/GetPutInProduct";
        #endregion

        #region 分类相关
        /// <summary>
        /// 精选分类 接口
        /// </summary>
        internal const string CategoryChosen_Get = "Category/GetCustomerCategory";

        /// <summary>
        /// 聚合分类
        /// </summary>
        internal const string ProductChosenCategory_Get = "Chosen/GetProductChosenCategory";
        #endregion

        #region 用户收货地址相关

        /// <summary>
        /// 根据ID获取一条用户收货地址
        /// </summary>
        internal const string Shopping_UserInfo_GetOneByID = "UserInfo/GetOneByID";

        /// <summary>
        /// 根据UID获取用户收货地址列表，默认更新时间倒排
        /// </summary>
        internal const string Shopping_UserInfo_GetListByUID = "UserInfo/GetListByUID";
        #endregion

        #region 商品相关
        /// <summary>
        /// 获取商品详情页微信小程序二维码
        /// </summary>
        internal const string Shopping_Product_WxShortCode = "Product/GetWxShortCode";

        /// <summary>
        ///  获取商品列表 返回销售价最低的sku
        /// </summary>
        internal const string Shopping_Product_GetListForSumPriceLowest = "Product/SumPriceLowest/GetList";

        /// <summary>
        /// 获取商品详情 返回销售价最低的sku
        /// </summary>
        internal const string Shopping_Product_GetDetailForSumPriceLowest = "Product/SumPriceLowest/GetDetail";

        /// <summary>
        /// 获取商品 营销活动价格
        /// </summary>
        internal const string Shopping_Product_ActivityPrice = "Product/Activity/Price";
        #endregion

        #region 商品普通分类
        /// <summary>
        /// 获取一级分类
        /// </summary>
        internal const string Shopping_Category_Parent = "Category/Parent/GetList";

        /// <summary>
        /// 获取二级分类
        /// </summary>
        internal const string Shopping_Category_Children = "Category/Children/GetList";
        #endregion

        #region GIS

        /// <summary>
        /// 根据经纬度获取 省市区信息
        /// </summary>
        internal const string Shopping_GIS_GetLocat = "GIS/GetLocat";

        #endregion

        /// <summary>
        /// 支付回调（验签）
        /// </summary>
        internal const string Shopping_Notify_PayNotifySign = "Notify/PayNotifyBySign";


        /// <summary>
        /// 自动审核自动确认退款
        /// </summary>
        internal const string ReturnOrder_AutoApproveAndDelivered = "ReturnOrder/AutoApproveAndDelivered";

        /// <summary>
        /// 订单取消
        /// </summary>
        internal const string Shopping_Order_Cancel = "Order/Cancel";

        /// <summary>
        /// 批量定制单支付回调（验签）
        /// </summary>
        internal const string Shopping_Notify_BCustomPayNotifySign = "Notify/BCustomPayNotifyBySign";

        /// <summary>
        /// 批量定制单取消
        /// </summary>
        internal const string Shopping_BatchCustomOrder_Cancel = "BatchCustom/Order/Cancel";

        /// <summary>
        /// 批量定制单 退单 确认打款
        /// </summary>
        internal const string Shopping_BatchCustomReturnOrder_Delivered = "BatchCustom/ReturnOrder/Delivered";

        /// <summary>
        /// 批量定制单 退单 确认打款
        /// </summary>
        internal const string Shopping_Notify_BCustomRefundNotifySigned = "Notify/BCustomRefundNotifySigned";

        /// <summary>
        /// 批量定制单--退款申请
        /// </summary>
        internal const string Shopping_BatchCustomOrder_ApplyReturn = "BatchCustom/Order/ApplyReturn";

        #region 抖音小程序相关

        /// <summary>
        /// 抖音小程序商品审核通知
        /// </summary>
        internal const string Tiktok_Product_Notify = "TiktokApplet/ProductNotify";

        /// <summary>
        /// 预下单节点
        /// </summary>
        internal const string Tiktok_Order_PreCreate = "TiktokApplet/PreCreateOrder";

        /// <summary>
        /// 退款扩展点
        /// </summary>
        internal const string Tiktok_Refund_Callback = "TiktokApplet/RefundCallback";

        #endregion

        /// <summary>
        /// 自提核销查询订单信息
        /// </summary>
        internal const string Shopping_Order_Verify_Query = "Order/Verify/Query";

        /// <summary>
        /// 自提码验证
        /// </summary>
        internal const string Shopping_Order_PickUp_Verify = "Order/PickUp/Verify";
    }
}
