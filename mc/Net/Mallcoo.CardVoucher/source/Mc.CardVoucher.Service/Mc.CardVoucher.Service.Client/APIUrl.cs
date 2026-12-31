using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Service.Client
{
    /// <summary>
    /// 接口路径
    /// </summary>
    internal class APIUrl
    {
        /// <summary>
        /// 测试
        /// </summary>
        internal const string Test = "test/index";

        #region 后台基础接口

        /// <summary>
        /// 校验VCode
        /// </summary>
        internal const string CheckVCode = "Coupon/CheckVCode";

        /// <summary>
        /// 券核销
        /// </summary>
        internal const string Verification = "Coupon/Verification";

        /// <summary>
        /// 修改微信审核状态
        /// </summary>
        internal const string UpdateWXCheckState = "Coupon/UpdateWXCheckState";

        /// <summary>
        /// 微信修改领取状态
        /// </summary>
        internal const string WXUpdateReceiveState = "Coupon/WXUpdateReceiveState";

        /// <summary>
        /// 修改领取状态
        /// </summary>
        internal const string UpdateReceiveState = "Coupon/UpdateReceiveState";

        /// <summary>
        /// 微信删除券
        /// </summary>
        internal const string WXDeleteCoupon = "Coupon/WXDeleteCoupon";

        /// <summary>
        /// 删除券
        /// </summary>
        internal const string DeleteCoupon = "Coupon/DeleteCoupon";

        /// <summary>
        /// 操作卡券系统配置
        /// </summary>
        internal const string OperatingCouponConfig = "Coupon/OperatingCouponConfig";

        /// <summary>
        /// 获取商场关于卡券系统的配置信息
        /// </summary>
        internal const string GetCouponConfig = "Coupon/GetCouponConfig";

        /// <summary>
        /// 猫管家核销已列表查询
        /// </summary>
        internal const string GetVerifyList = "Coupon/GetVerifyList";

        /// <summary>
        /// 获取用户在商场的核销统计数据
        /// </summary>
        internal const string GetUserToMallVerifyStatistics = "Coupon/GetUserToMallVerifyStatistics";

        /// <summary>
        /// 验证短信验证码正确性
        /// </summary>
        internal const string CheckSMSCode = "Coupon/CheckSMSCode";

        /// <summary>
        /// 发送短信验证码
        /// </summary>
        internal const string SendSMSCode = "Coupon/SendSMSCode";

        /// <summary>
        /// 查询用户在商户的每日核销统计数据
        /// </summary>
        internal const string GetDailyUserToShopVerifyStatistics = "Coupon/GetDailyUserToShopVerifyStatistics";

        /// <summary>
        /// 初始化投放
        /// </summary>
        internal const string InitPutIn = "Coupon/InitPutIn";

        /// <summary>
        /// 初始化投放V2
        /// </summary>
        internal const string InitPutInV2 = "Coupon/InitPutInV2";

        /// <summary>
        /// 操作投放库存
        /// </summary>
        internal const string OperatingPutInStoreCount = "Coupon/OperatingPutInStoreCount";

        /// <summary>
        /// 获取券模板集合
        /// </summary>
        internal const string GetCouponRuleList = "Coupon/GetCouponRuleList";

        /// <summary>
        /// 重置投放的库存
        /// </summary>
        internal const string ResettingPutInStock = "Coupon/ResettingPutInStock";

        #endregion

        #region C端基础接口

        /// <summary>
        /// 获取可以显示在前台的卡券模板集合
        /// </summary>
        internal const string GetCouponRuleList_Lapp = "Coupon/GetCouponRuleList_Lapp";

        /// <summary>
        /// 获取当前用户和对应商场下的某个票券
        /// </summary>
        internal const string GetMallByUser_Lapp = "Coupon/GetMallByUser_Lapp";

        /// <summary>
        /// 商户口令核销
        /// </summary>
        internal const string ShopPasswordVerification_Lapp = "Coupon/ShopPasswordVerification_Lapp";

        /// <summary>
        /// 获取用户卡券集合
        /// </summary>
        internal const string GetUserCouponByMallList_Lapp = "Coupon/GetUserCouponByMallList_Lapp";

        /// <summary>
        /// 领券
        /// </summary>
        internal const string GetCoupon_Lapp = "Coupon/GetCoupon_Lapp";

        /// <summary>
        /// 多券领取接口
        /// </summary>
        internal const string GetMultiCoupon_Lapp = "Coupon/GetMultiCoupon_Lapp";

        /// <summary>
        /// 获取商场下用户历史券数据
        /// </summary>
        internal const string GetUserHistoryCoupon_Lapp = "Coupon/GetUserHistoryCoupon_Lapp";

        /// <summary>
        /// 轻应用删除券
        /// </summary>
        internal const string DeleteCoupon_Lapp = "Coupon/DeleteCoupon_Lapp";

        /// <summary>
        /// 根据mallid和shopidlist获取券模板
        /// </summary>
        internal const string GetCVRByMallIDAndShopIDList = "Coupon/GetCVRByMallIDAndShopIDList";

        /// <summary>
        /// 券合并
        /// </summary>
        internal const string CouponMerge = "Coupon/CouponMerge";

        /// <summary>
        /// 获取某商场下用户指定的券
        /// </summary>
        internal const string GetUserAppointCouponList_Lapp = "Coupon/GetUserAppointCouponList_Lapp";

        /// <summary>
        /// 获取业态与商户信息
        /// </summary>
        internal const string GetShopAndCommercialType_Lapp = "Coupon/GetShopAndCommercialType_Lapp";

        /// <summary>
        /// C端口令核销
        /// </summary>
        internal const string PasswordVerification_Lapp = "Coupon/PasswordVerification_Lapp";

        /// <summary>
        /// 券模板ID查券
        /// </summary>
        internal const string GetCVRByMallIDAndID = "Coupon/GetCVRByMallIDAndID";

        /// <summary>
        /// 券模板ID List查券List
        /// </summary>
        internal const string GetCVRByMallIDAndIDList = "Coupon/GetCVRByMallIDAndIDList";

        /// <summary>
        /// 事务ID查券
        /// </summary>
        internal const string GetCouponListByBussinessID_Lapp = "Coupon/GetCouponListByBussinessID_Lapp";

        /// <summary>
        /// 领券撤销
        /// </summary>
        internal const string CouponGetCancelByBussinessID = "Coupon/CouponGetCancelByBussinessID";

        /// <summary>
        /// 检查是否可以团购撤销
        /// </summary>
        internal const string CheckGroupbuyCancel = "Coupon/CheckGroupbuyCancel";

        /// <summary>
        /// 更新券状态接口参数[团购冻结与解冻专用]
        /// </summary>
        internal const string UpdateCouponState = "Coupon/UpdateCouponState";

        #endregion

        #region 券状态变更相关接口

        /// <summary>
        /// 取消核销接口
        /// </summary>
        internal const string CancelVerification = "CouponsStateChange/CancelVerification";

        #endregion

        #region 猫管家发券接口

        /// <summary>
        /// 发券接口
        /// </summary>
        internal const string SendCoupon = "SendCoupons/SendCoupon";

        /// <summary>
        /// 修改发券领取状态接口
        /// </summary>
        internal const string UpdateSendCouponReceiveState = "SendCoupons/UpdateSendCouponReceiveState";

        /// <summary>
        /// 通过发券ID查询券模板信息接口
        /// </summary>
        internal const string GetCardVoucherRuleBySCIID = "SendCoupons/GetCardVoucherRuleBySCIID";

        /// <summary>
        /// 微信回调发券接口
        /// </summary>
        internal const string WXCallbackToSendCoupon = "SendCoupons/WXCallbackToSendCoupon";

        /// <summary>
        /// 猫管家发券
        /// </summary>
        internal const string GetCoupon_MG = "SendCoupons/GetCoupon_MG";

        /// <summary>
        /// 获取猫管家投放的券模板列表
        /// </summary>
        internal const string GetPutInCouponRuleList = "OfflineCoupon/GetPutInCouponRuleList";

        #endregion

        #region 猫管家2.0

        /// <summary>
        /// 获取发券列表
        /// </summary>
        internal const string GetCatCouponList = "CatManager/GetCouponList";

        /// <summary>
        /// 冻结库存
        /// </summary>
        internal const string FrozenStock = "CatManager/FrozenStock";

        /// <summary>
        /// 解冻库存
        /// </summary>
        internal const string ResetFrozenStock = "CatManager/ResetFrozenStock";

        /// <summary>
        /// 确认发放人
        /// </summary>
        internal const string SureCallbackToCatManager = "CatManager/GetUserWithCoupon";

        /// <summary>
        /// 确认发券
        /// </summary>
        internal const string ConfirmGrant = "CatManager/SendCoupon";

        /// <summary>
        /// 收券列表
        /// </summary>
        internal const string GetReceiveList = "CatManager/GetReceiveList_Lapp";

        /// <summary>
        /// 全部领取
        /// </summary>
        internal const string ReceiveAllCoupon = "CatManager/ReceiveCoupon";

        /// <summary>
        /// 再发一位
        /// </summary>
        internal const string SendAgain = "CatManager/SendCouponAgain";

        /// <summary>
        /// 获取选择的券列表
        /// </summary>
        internal const string GetOptCouponList = "CatManager/GetOptCouponList";

        /// <summary>
        /// 微信回调发券接口
        /// </summary>
        internal const string GetWXCallbackToCatManager = "CatManager/WXCallbackToCatManager";

        #endregion 

        #region 小票二维码

        /// <summary>
        /// 小票二维码微信回调接口
        /// </summary>
        internal const string SmallTicketQrCodeWXCallback = "SmallTicketQrCode/WXCallback";

        #endregion

        #region 商户关联关系

        /// <summary>
        /// 更新商户关联关系接口
        /// </summary>
        internal const string UpdateShopAssociationRelation = "ShopAssociationRelation/UpdateShopAssociationRelation"; 

        #endregion
    }
}
