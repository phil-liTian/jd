using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.Client.V1
{
    /// <summary>
    /// 接口地址
    /// </summary>
    internal class APIUrl
    {
        /// <summary>
        /// 接口测试
        /// </summary>
        internal const string TestInvoke = "test/invoke";

        /// <summary>
        /// 发券接口
        /// </summary>
        internal const string SendCoupon = "Coupon/Operating/v1/Send";

        /// <summary>
        /// 券核销接口
        /// </summary>
        internal const string UseCoupon = "Coupon/Operating/v1/Use";

        /// <summary>
        /// 校验VCode
        /// </summary>
        internal const string CheckVCode = "Coupon/Operating/v1/CheckVCode";


        /// <summary>
        /// 券合并
        /// </summary>
        internal const string Merge = "Coupon/Operating/v1/Merge";

        /// <summary>
        /// 口令核销
        /// </summary>
        internal const string PasswordUse = "Coupon/Operating/v1/PasswordUse";

        /// <summary>
        /// 删除券
        /// </summary>
        internal const string Delete = "Coupon/Operating/v1/Delete";

        /// <summary>
        /// 券冻结与解冻(恢复正常)
        /// </summary>
        internal const string FreezeAndThawAllSuccess = "Coupon/Operating/v1/FreezeAndThaw";

        /// <summary>
        /// 券冻结与解冻(恢复正常)【V2】
        /// </summary>
        internal const string FreezeAndThaw = "Coupon/Operating/v2/FreezeAndThaw";

        /// <summary>
        /// 领取指定券
        /// </summary>
        internal const string ReceiveByVCode = "Coupon/Operating/v1/Receive/ByVCode";

        /// <summary>
        /// 券撤销核销
        /// </summary>
        internal const string CancelVerifi = "Coupon/Operating/v1/CancelVerifi";

        /// <summary>
        /// 券撤销核销Check
        /// </summary>
        internal const string CancelVerifiCheck = "Coupon/Operating/v1/CancelVerifiCheck";

        /// <summary>
        /// 券撤销领取（券作废）
        /// </summary>
        internal const string CancelByBusinessID = "Coupon/Operating/v1/CancelByBusinessID";

        /// <summary>
        /// 券撤销领取（券作废）Check【单BusinessID】
        /// </summary>
        internal const string CheckCancelByBusinessID = "Coupon/Operating/v1/CheckCancelByBusinessID";

        /// <summary>
        /// 券撤销领取（券作废）Check【多BusinessID】
        /// </summary>
        internal const string CheckCancelByBusinessIDs = "Coupon/Operating/v1/CheckCancel/ByBusinessIDs";

        ///// <summary>
        ///// 查询当前用户当前时间点可以使用的优惠券列表
        ///// </summary>
        //internal const string QueryCurrentUsableCouponList = "Coupon/Query/v1/QueryCurrentUsableCouponList";

        /// <summary>
        /// 查询当前商场已被核销的券列表
        /// </summary>
        internal const string QueryShopVerifyCouponList = "Coupon/Query/v1/QueryShopVerifyCouponList";

        /// <summary>
        /// 查询单张券的基本信息
        /// </summary>
        internal const string QuerySingleCouponBasicMessage = "Coupon/Query/v1/QuerySingleCouponBasicMessage";

        /// <summary>
        /// 投放批量接口，支持新增投放，修改投放，删除投放
        /// </summary>
        internal const string PutInCouponBatch = "Coupon/Operating/v1/PutInCouponBatch";

        /// 通过商场ID+券模板ID批量查询券模板接口
        /// </summary>
        internal const string CVRByMallIDAndIDs = "Coupon/Query/v1/CVRByMallIDAndIDs";

        /// <summary>
        /// 根据UID查询该用户所有指定的券（分页）
        /// </summary>
        internal const string CouponPageByUID = "Coupon/Query/v1/CouponPageByUID";

        /// <summary>
        /// 根据CouponID或VCode获取指定券的明细
        /// </summary>
        internal const string CouponByIDOrVCode = "Coupon/Query/v1/CouponByIDOrVCode";

        /// <summary>
        /// 根据渠道枚举值查询渠道数据
        /// </summary>
        internal const string GetPutInChannelList = "Coupon/Query/v1/GetPutInChannelList";

        #region 猫管家发券相关接口集合

        /// <summary>
        /// 猫管家发券
        /// </summary>
        internal const string CatManager_GetCouponRuleList = "Coupon/Catmanager/v1/GetCouponRuleList";

        /// <summary>
        /// 猫管家发券-生成发券二维码
        /// </summary>
        internal const string CatManager_GenerateCouponQR = "Coupon/Catmanager/v1/GenerateCouponQR";

        /// <summary>
        /// 猫管家发券-显示发券二维码中券的详情
        /// </summary>
        internal const string CatManager_GetQRCouponList = "Coupon/Catmanager/v1/GetQRCouponList";

        /// <summary>
        /// 猫管家发券-查询用户信息
        /// </summary>
        internal const string CatManager_QueryUserInfo = "Coupon/Catmanager/v1/QueryUserInfo";

        /// <summary>
        /// 猫管家发券-发券
        /// </summary>
        internal const string CatManager_SendCatCoupon = "Coupon/Catmanager/v1/SendCatCoupon";

        /// <summary>
        /// 提供给微信的回调接口
        /// </summary>
        internal const string CatManager_WXCallbackToCatManager = "Coupon/Catmanager/v1/WXCallbackToCatManager";

        /// <summary>
        /// 猫管家发券-释放冻结
        /// </summary>
        internal const string CatManager_ReleaseCouponQR = "Coupon/Catmanager/v1/ReleaseCouponQR";

        /// <summary>
        /// 轻应用端的用户领取的券列表
        /// </summary>
        internal const string CatManager_GetRecieveCatCouponList = "Coupon/Catmanager/v1/GetRecieveList";

        /// <summary>
        /// 轻应用端的领取全部券
        /// </summary>
        internal const string CatManager_RecieveALLCatCoupon = "Coupon/Catmanager/v1/RecieveALLCatCoupon";

        #endregion

        /// <summary>
        /// 根据券ID或VCode获取其对应的所有生命周期的列表
        /// </summary>
        internal const string GetListByIDOrVCode = "Coupon/LifeCycle/v1/GetList/ByIDOrVCode";

        #region 券统计相关接口

        /// <summary>
        /// 猫管家发券-券模板列表
        /// 获取券发放统计列表（分页，支持按照券名称查询）
        /// </summary>
        internal const string GetSendStatisticsList = "Coupon/Statistics/v1/GetSendList";

        /// <summary>
        /// 券发放统计明细（分页，每日发放明细）
        /// </summary>
        internal const string GetDetailSendStatisticsList = "Coupon/Statistics/v1/GetDetailSendList";

        /// <summary>
        /// 券发放统计数量（分页，每日/每月 数量统计）
        /// </summary>
        internal const string GetCountSendStatisticsList = "Coupon/Statistics/v1/GetCountSendList";

        /// <summary>
        /// 获取券核销统计列表（分页，支持按照券名称来查询）
        /// </summary>
        internal const string GetUseStatisticsList = "Coupon/Statistics/v1/Get/UseList/";

        /// <summary>
        /// 券核销统计数量（分页，每日/每月 数量统计）
        /// </summary>
        internal const string GetCountUseStatisticsList = "Coupon/Statistics/v1/GetCount/UseList/";

        /// <summary>
        /// 撤销核销记录列表（分页）
        /// 核销方为此商户or商场的券的撤销记录（按操作时间倒叙排列）
        /// </summary>
        internal const string GetCancelUseList = "Coupon/Statistics/v1/GetCancel/UseList/";

        /// <summary>
        /// 核销明细列表 分页，按核销时间倒叙排列
        /// </summary>
        internal const string GetUseDetailList = "Coupon/Statistics/v1/GetUse/DetailList/";

        #endregion

        #region 开放平台相关接口
        /// <summary>
        /// 获取券模板与对应投放库存信息接口【第三方平台专用】
        /// </summary>
        internal const string Open_GetPutInManage = "Coupon/OpenAPI/v1/GetPutInCouponRuleManage";

        /// <summary>
        /// 多券领取接口【第三方平台专用】
        /// </summary>
        internal const string Open_GetMultiCoupon = "Coupon/OpenAPI/v1/GetMultiCoupon";

        /// <summary>
        /// 券核销接口【第三方平台专用】
        /// 注：支持“停车券”核销
        /// </summary>
        internal const string Open_UseCoupon = "Coupon/OpenAPI/v1/UseCoupon";

        /// <summary>
        /// 券核销接口【第三方平台专用】
        /// 注：不支持“停车券”核销
        /// </summary>
        internal const string Open_UseCoupon_CanNotUsePark = "Coupon/OpenAPI/v1/UseCoupon/CanNotUsePark";

        /// <summary>
        /// 券批量核销接口【第三方平台专用】
        /// 注：不支持“停车券”核销
        /// </summary>
        internal const string Open_BatchUseCoupon_CanNotUsePark = "Coupon/OpenAPI/v2/BatchUseCoupon/CanNotUsePark";

        /// <summary>
        /// 核销撤销接口【第三方平台专用】
        /// </summary>
        internal const string Open_CancelUse = "Coupon/OpenAPI/v1/CancelUse";

        /// <summary>
        /// 获取当前用户在特点商户下可以核销的券列表接口【第三方平台专用】
        /// </summary>
        internal const string Open_GetCouponByUserAndShop = "Coupon/OpenAPI/v1/GetCouponByUserAndShop";

        /// <summary>
        /// 通过券码获取券信息接口【第三方平台专用】
        /// 注：支持“停车券”核销
        /// </summary>
        internal const string Open_GetCouponByVCode = "Coupon/OpenAPI/v1/GetCouponByVCode";

        /// <summary>
        /// 通过券码获取券信息接口【第三方平台专用】
        /// 注：不支持“停车券”核销
        /// </summary>
        internal const string Open_GetCouponByVCode_CanNotUsePark = "Coupon/OpenAPI/v1/GetCouponByVCode/CanNotUsePark";

        /// <summary>
        /// 券作废（券领取撤销）接口【第三方平台专用】
        /// </summary>
        internal const string Open_CancelByBusinessID = "Coupon/OpenAPI/v1/CancelByBusinessID";

        /// <summary>
        /// 根据UID查询该用户所有指定的券（分页）【第三方平台专用】
        /// </summary>
        internal const string Open_CouponPageByUID = "Coupon/OpenAPI/v1/CouponPageByUID";

        /// <summary>
        /// 根据CouponID或VCode获取指定券的明细【第三方平台专用】
        /// </summary>
        internal const string Open_CouponByIDOrVCode = "Coupon/OpenAPI/v1/CouponByIDOrVCode";

        /// <summary>
        /// 批量新增第三方券码到数据库中【第三方平台专用】
        /// </summary>
        internal const string Open_ThirdVCodeBatchAdd = "Coupon/OpenAPI/v1/ThirdVCode/BatchAdd";

        /// <summary>
        /// 根据券码批量查询券状态【第三方平台专用】
        /// </summary>
        internal const string Open_GetBatchUseStateByVCode = "Coupon/OpenAPI/v1/GetBatchUseState/ByVCode";

        #endregion 

        /// <summary>
        /// 获取券模板集合【券模板ID必须有值，投放ID为选填如果没有投放ID着不查询对应的投放库存信息】
        /// </summary>
        internal const string GetCouponRuleList = "Coupon/Query/v1/CouponRuleList";

        /// <summary>
        /// 获取可以显示在前台的卡券模板集合【C端接口】
        /// </summary>
        internal const string GetCouponRuleList_Lapp = "Coupon/Query/v1/CouponRuleList_Lapp";

        /// <summary>
        /// 获取某商场下用户指定的券
        /// </summary>
        internal const string GetUserAppointCouponList_Lapp = "Coupon/Query/v1/UserAppointCouponList_Lapp";

        /// <summary>
        /// 获取需要升级到新版猫管家的MallID
        /// </summary>
        internal const string GetNeedUpdateMallIDs = "Coupon/Query/v1/GetNeedUpdateMallIDs";

        /// <summary>
        /// 根据事务ID集合获取对应的卡券集合
        /// </summary>
        internal const string GetCouponListByBusinessIDs = "Coupon/Query/v1/CouponList/ByBusinessIDs";

        #region 后台发券
        /// <summary>
        /// 根据ID获取后台发券任务信息
        /// </summary>
        internal const string GetmppicrByID = "Coupon/MPPut/v1/Getmppicr/ByID";
        #endregion

        #region 用户领券相关

        /// <summary>
        /// 通过发券ID查询券模板信息接口
        /// </summary>
        internal const string GetCardVoucherRuleBySCIID = "Coupon/Query/v1/CardVoucherRule/BySCIID";

        #endregion

        /// <summary>
        /// 根据券模板ID获取其对应商户以及业态基本信息
        /// </summary>
        internal const string GetShopByCVRID = "Coupon/Query/v1/Shop/ByCVRID";

        /// <summary>
        /// 获取商场关于卡券系统的配置信息
        /// </summary>
        internal const string GetCouponConfig = "Coupon/Query/v1/MallConfig";

        /// <summary>
        /// 批量新增第三方券码到数据库中
        /// </summary>
        internal const string ThirdVCodeBatchAdd = "Coupon/Operating/v1/ThirdVCode/BatchAdd";

        /// <summary>
        /// 获取当前用户的指定一张卡券详细信息
        /// </summary>
        internal const string GetCVIDetailByIDAndUser = "Coupon/Query/v1/CouponDetail/ByIDAndUser";


        #region 我的券列表查询（支持多种组合条件，查询某个用户的券列表）

        /// <summary>
        /// 我的券列表查询（支持多种组合条件，查询某个用户的券列表）
        /// </summary>
        internal const string GetMyCouponList = "Coupon/Query/v1/MyCouponList/BySearch";

        /// <summary>
        /// 我的券数量查询（支持多种组合条件，查询某个用户的券数量）
        /// </summary>
        internal const string GetMyCouponCount = "Coupon/Query/v1/MyCouponCount/BySearch";

        #endregion

        /// <summary>
        /// 获取投放信息集合（根据投放ID集合）
        /// </summary>
        internal const string GetPutListByIDs = "Coupon/Query/v1/GetPutList/ByIDs";

        /// <summary>
        /// 获取可用券模板集合
        /// </summary>
        internal const string GetRules = "Coupon/Query/v1/GetRules";

    }
}
