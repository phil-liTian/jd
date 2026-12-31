using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Client
{
    /// <summary>
    /// 接口地址
    /// </summary>
    internal class APIUrl
    {
        /// <summary>
        /// 车场列表地址（首页下拉）
        /// </summary>
        internal const string ParkIndexList = "Park/IndexList";

        /// <summary>
        /// 车场列表地址
        /// </summary>
        internal const string ParkList = "Park/List";

        /// <summary>
        /// 车场基本信息
        /// </summary>
        internal const string ParkBaseInfo = "Park/ParkBaseInfo";

        /// <summary>
        /// 车场基本信息
        /// </summary>
        internal const string ParkBaseInfoWithoutDesc = "Park/ParkBaseInfoWithoutDesc";

        /// <summary>
        /// 车场详情地址
        /// </summary>
        internal const string ParkDetail = "Park/ParkDetail";

        /// <summary>
        /// 获取停车费地址
        /// </summary>
        internal const string GetParkFee = "ParkFee/GetParkFee";

        /// <summary>
        /// 获取费用快照地址
        /// </summary>
        internal const string GetParkFeeSnapShot = "ParkFee/GetParkFeeSnapShot";

        /// <summary>
        /// 生成线下停车费订单地址
        /// </summary>
        internal const string SetParkFee = "ParkFee/SetParkFee";

        /// <summary>
        /// 获取常用车牌地址
        /// </summary>
        internal const string CommonPlateList = "ParkFee/GetCommonPlateList";

        /// <summary>
        /// 获取常用车牌地址
        /// </summary>
        internal const string CommonPlateListV2 = "ParkFee/GetCommonPlateListV2";

        /// <summary>
        /// 删除常用车牌地址
        /// </summary>
        internal const string DelCommonPlateList = "ParkFee/DelCommonPlateList";

        /// <summary>
        /// 获取停车券地址
        /// </summary>
        internal const string GetParkCoupon = "ParkFee/GetParkCoupon";

        /// <summary>
        /// 获取停车券使用信息地址
        /// </summary>
        internal const string GetCouponUseInfo = "ParkFee/GetCouponUseInfo";

        /// <summary>
        /// 支付停车费地址
        /// </summary>
        internal const string PayParkFee = "ParkFee/PayParkFee";

        /// <summary>
        /// 支付停车费地址
        /// </summary>
        internal const string PayParkFeeV2 = "ParkFee/PayParkFeeV2";

        /// <summary>
        /// 支付停车费地址
        /// </summary>
        internal const string PayParkFeeV3 = "ParkFee/PayFeeV31";

        /// <summary>
        /// 支付停车费地址
        /// </summary>
        internal const string PayParkFeeCustom = "ParkFee/PayParkFeeCustom";

        /// <summary>
        /// 获取支付订单列表
        /// </summary>
        internal const string ParkFeeOrderList = "ParkFee/GetParkFeeOrderList";

        /// <summary>
        /// 获取停车费订单详情
        /// </summary>
        internal const string ParkFeeOrderDetail = "ParkFee/GetParkFeeOrderDetail";

        /// <summary>
        /// 获取车辆位置
        /// </summary>
        internal const string GetCarLocation = "Park/GetCarLocation";

        /// <summary>
        /// 获取车辆位置，不验证楼层
        /// </summary>
        internal const string GetCarLocationNotCheck = "Park/GetCarLocationNotCheck";

        /// <summary>
        /// 设置会员权益
        /// </summary>
        internal const string SetUserRight = "ParkFee/SetUserRight";

        /// <summary>
        /// 获取会员权益
        /// </summary>
        internal const string GetUserRight = "ParkFee/GetUserRight";

        /// <summary>
        /// 发票申领
        /// </summary>
        internal const string Apply = "Invoice/Apply";

        /// <summary>
        /// 发票列表
        /// </summary>
        internal const string List = "Invoice/List";

        /// <summary>
        /// 发票详情
        /// </summary>
        internal const string Detail = "Invoice/Detail";

        /// <summary>
        /// 发票配置
        /// </summary>
        internal const string InvoiceSet = "Invoice/InvoiceSet";

        /// <summary>
        /// 获取推荐的空车位列表
        /// </summary>
        internal const string GetCarPlaceList = "Park/GetCarPlaceList";

        /// <summary>
        /// 预定车位
        /// </summary>
        internal const string BookCarPlace = "Park/BookCarPlace";

        /// <summary>
        /// 预定车位（天河城定制）
        /// </summary>
        internal const string GetCarPlaceListV2 = "Park/GetCarPlaceListV2";

        ///// <summary>
        ///// 获取缴费列表
        ///// </summary>
        //internal const string OrderList = "ParkOrder/List";

        /// <summary>
        /// 支付宝中车牌换取
        /// </summary>
        internal const string PlateNoQuery = "AliPay/PlateNoQuery";

        /// <summary>
        /// 支付宝中停车券获取
        /// </summary>
        internal const string GetParkCouponInAlipay = "AliPay/GetParkCouponInAlipay";

        /// <summary>
        /// 支付宝中查询停车费
        /// </summary>
        internal const string GetParkFeeInAlipay = "AliPay/GetParkFeeInAlipay";


        // <summary>
        /// 获取绑定车牌集合（商场，用户下）
        /// </summary>
        internal const string GetBindCarList = "BindCar/BindCarList";

        // <summary>
        /// 获取用户选择的权益（线下）
        /// </summary>
        internal const string GetUserDeductionTypes = "BindCar/GetUserDeductionTypes";

        // <summary>
        /// 获取车场配置的权益（线下）
        /// </summary>
        internal const string GetOfflineDeductionTypes = "BindCar/GetOfflineDeductionTypes";
        // <summary>
        /// 获取车场配置的权益（线下）V3
        /// </summary>
        internal const string GetOfflineOrderRecord = "BindCar/GetOfflineOrderRecord";
        /// 获取车场配置的权益（线下）V3 优惠2.0
        /// </summary>
        internal const string GetOfflineOrderRecordV3 = "BindCar/GetOfflineOrderRecordV3";
        // <summary>
        /// 获取车场配置的权益（线下）
        /// </summary>
        internal const string GetOfflineDeductionTypesByMallID = "BindCar/GetOfflineDeductionTypesByMallID";


        // <summary>
        /// 获取绑定相关配置
        /// </summary>
        internal const string GetBindCarSetting = "BindCar/GetBindCarSetting";

        // <summary>
        /// 获取商场高级配置
        /// </summary>
        internal const string GetAuthConfig = "BindCar/GetAuthConfig";

        // <summary>
        /// 获取车场高级配置
        /// </summary>
        internal const string GetParkAuthConfig = "BindCar/GetParkAuthConfig";

        // <summary>
        /// 获取车辆支付宝代扣状态
        /// </summary>
        internal const string GetAgreementQuery = "Alipay/GetAgreementQuery";

        // <summary>
        /// 获取绑车管理信息
        /// </summary>
        internal const string GetBindCarManageInfo = "BindCar/GetBindCarManageInfo";

        /// <summary>
        /// 获取版本号
        /// </summary>
        internal const string GetVerSionNumber = "Park/GetVersionNumber";

        #region  by wulefu 2018-02-05
        /// <summary>
        /// 获取停车费地址
        /// </summary>
        internal const string GetParkFeeLimited = "ParkFee/GetParkFeeLimited";

        /// <summary>
        /// 获取费用快照地址
        /// </summary>
        internal const string GetParkFeeSnapShotLimited = "ParkFee/GetParkFeeSnapShotLimited";

        /// <summary>
        /// 获取停车券地址
        /// </summary>
        internal const string GetParkCouponLimited = "ParkFee/GetParkCouponLimited";

        #endregion

        #region  成都万象城 add by wulefu 2018-02-26

        /// <summary>
        /// 去重并新增小票记录
        /// </summary>
        internal const string AddTicket = "ParkFee/AddTicket";

        /// <summary>
        /// 支付停车费地址
        /// </summary>
        internal const string PayParkFeeHuaRun = "ParkFee/PayParkFeeHuaRun";

        #endregion

        // <summary>
        /// 获取车场首页车辆
        /// </summary>
        internal const string GetCarList = "BindCar/GetCarList";

        /// <summary>
        /// 入场通知
        /// </summary>
        internal const string EnterInfoNotify = "Open/EnterInfoNotify";
        /// <summary>
        /// 出场通知
        /// </summary>
        internal const string ExitInfoNotify = "Open/ExitInfoNotify";
        /// <summary>
        /// 缴费代扣
        /// </summary>
        internal const string PayOrder = "Open/PayOrder";

        /// <summary>
        /// 获取停车费地址---龙湖
        /// </summary>
        internal const string GetParkFeeLongFor = "ParkFee/GetParkFeeLongFor";

        /// <summary>
        /// 获取停车费地址----IFC
        /// </summary>
        internal const string GetParkFeeIFC = "ParkFee/GetParkFeeIFC";

        /// <summary>
        /// 获取停车费地址(初始化)
        /// </summary>
        internal const string GetParkFeeInit = "ParkFee/GetParkFeeDiscountInit";

        /// <summary>
        /// 获取费用快照地址
        /// </summary>
        internal const string GetParkFeeSnapShotV3 = "ParkFee/GetParkFeeSnapShotV3";

        // <summary>
        /// 绑定车牌
        /// </summary>
        internal const string BindCar = "BindCar/BindCarV3";

        // <summary>
        /// 删除绑定车牌
        /// </summary>
        internal const string UnBindCar = "BindCar/UnBindCar";

        // <summary>
        /// 通过MALLID和ParkCode来获取ParkID
        /// </summary>
        internal const string GetParkID = "Park/GetParkID";

        // <summary>
        /// 招行回调函数
        /// </summary>
        internal const string GetCMBNetPayment_CallBack = "BindCar/GetCMBNetPayment_CallBack";

        // <summary>
        /// 招行取消回调函数
        /// </summary>
        internal const string GetCMBCancel_CallBack = "BindCar/GetCMBCancel_CallBack";

        // <summary>
        /// 招行回调内容
        /// </summary>
        internal const string GetCMBCallBack = "BindCar/GetCMBCallBack";

        // <summary>
        /// 京东回调函数
        /// </summary>
        internal const string GetJDNetPayment_CallBack = "BindCar/GetJDNetPayment_CallBack";

        // <summary>
        /// 获取微信支付分
        /// </summary>
        internal const string GetWXPayPointPath = "BindCar/GetWXPayPointPath";

        #region 为定制中心提供的接口 add by wulefu 20190522

        internal const string GetUserInfoByPlateNo = "BindCar/GetUserInfoByPlateNo";

        #endregion
    }
}
