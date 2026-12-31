using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Enum.WxCoupon
{
    /// <summary>
    /// 微信接口类型
    /// </summary>
    public enum WxApiType
    {
        /// <summary>
        /// 微信券批次列表接口
        /// </summary>
        GetStockListApi = 100,
        /// <summary>
        /// 微信券批次详情接口
        /// </summary>
        GetStockDetailApi = 101,
        /// <summary>
        /// 获取批次核销/使用明细
        /// </summary>
        GetStockFlowApi = 102,
        /// <summary>
        /// 微信发券接口
        /// </summary>
        SendCouponApi = 200,
        /// <summary>
        /// 微信券详情接口
        /// </summary>
        GetCouponDetailApi = 201,
        /// <summary>
        /// 微信可用商户接口
        /// </summary>
        GetShopDetailApi = 300,
        /// <summary>
        /// 设置微信回调地址接口
        /// </summary>
        SetNotifyUrl = 400,
        /// <summary>
        /// 微信回调
        /// </summary>
        Notify = 401
    }
}