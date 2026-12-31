using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Code
{
    public enum CodeEnum
    {
        [Description("一般异常")]
        Exception = 1100,
        /// <summary>
        /// 车场不存在
        /// </summary>
        [Description("车场不存在")]
        ParkNotExsit = 1101,

        /// <summary>
        /// 商场不支持停车券支付
        /// </summary>
        [Description("商场不支持停车券支付")]
        NotSupportParkCoupon = 1102,

        #region 车场接口异常  1103-1123
        /// <summary>
        /// 第三方接口异常
        /// </summary>
        [Description("第三方接口异常")]
        ThirdPartyEx = 1103,

        /// <summary>
        /// 商场还未开通此服务
        /// </summary>
        [Description("商场还未开通此服务")]
        ThirdPartyIsNotSupport = 1104,

        /// <summary>
        ///  车场接口被禁用
        /// </summary>
        [Description("车场接口被禁用")]
        ThirPartyFreezed = 1105,

        /// <summary>
        /// 自定义头配置有误
        /// </summary>
        [Description("自定义头配置有误")]
        CustomHeaderError = 1106,

        /// <summary>
        /// Http编码配置有误
        /// </summary>
        [Description("Http编码配置有误")]
        HttpEncodingError = 1107,

        /// <summary>
        /// 底层Http请求异常
        /// </summary>
        [Description("底层Http请求异常")]
        HttpExcuteError = 1108,

        /// <summary>
        /// 接口返回解析异常
        /// </summary>
        [Description("接口返回解析异常")]
        ResAnalysisError = 1109,

        /// <summary>
        /// 接口返回错误信息
        /// </summary>
        [Description("接口返回错误信息")]
        FromResError = 1110,

        /// <summary>
        /// 资源不足
        /// </summary>
        [Description("资源不足")]
        ResourceNoEnough = 1111,
        #endregion

        #region 车场订单类异常  1124-1134
        /// <summary>
        /// 订单不存在
        /// </summary>
        [Description("订单不存在")]
        OrderNotExsit = 1124,

        /// <summary>
        /// 订单价格有误
        /// </summary>
        [Description("订单价格有误")]
        OrderPriceError = 1125,

        /// <summary>
        /// 订单状态有误
        /// </summary>
        [Description("订单状态有误")]
        OrderStatusError = 1126,

        /// <summary>
        /// 订单超时
        /// </summary>
        [Description("订单超时")]
        OrderOut = 1127,

        /// <summary>
        /// 订单不存在
        /// </summary>
        [Description("退款订单不存在")]
        RefundOrderNotExsit = 1128,

        /// <summary>
        /// 存在待支付订单
        /// </summary>
        [Description("存在待支付订单")]
        WaitPayOrderExist = 1129,

        /// <summary>
        /// 停车费金额变更
        /// </summary>
        [Description("停车费金额变更")]
        ParkFeeChange = 1130,

        /// <summary>
        /// 需要重新下单
        /// </summary>
        [Description("需要重新下单")]
        NeedCreateOrderAgain = 1131,

        /// <summary>
        /// 订单已取消
        /// </summary>
        [Description("订单已取消")]
        OrderCancel = 1132,

        /// <summary>
        /// 订单已取消
        /// </summary>
        [Description("回调通知处理中")]
        NotifyCalling = 1133,

        [Description("支付中心预下单失败")]
        CreatePayOrderFail = 1134,

        #endregion

        #region 发票       1135-1141
        /// <summary>
        /// 车场不支持申领发票
        /// </summary>
        [Description("车场不支持申领发票")]
        InvoiceNotSupport = 1135,

        /// <summary>
        /// 发票记录不存在
        /// </summary>
        [Description("发票记录不存在")]
        InvoiceNotExsit = 1136,
        #endregion

        #region 会员权益     1142-1151
        /// <summary>
        /// 该会员等级未配置权益
        /// </summary>
        [Description("该会员等级未配置权益")]
        RightConfigNotExsit = 1142,

        /// <summary>
        /// 该会员等级不享受权益
        /// </summary>
        [Description("该会员等级不享受权益")]
        RightNotExsit = 1143,

        /// <summary>
        /// 该会员的权益已被使用
        /// </summary>
        [Description("该会员的权益已被使用")]
        RightHasUsed = 1144,

        /// <summary>
        /// 权益记录不存在
        /// </summary>
        [Description("权益记录不存在")]
        RightRecordNotExist = 1145,

        /// <summary>
        /// 权益已过期
        /// </summary>
        [Description("权益已过期")]
        RightHasExpired = 1146,

        /// <summary>
        /// 该会员的补贴已被使用
        /// </summary>
        [Description("该会员的补贴已被使用")]
        AllowanceHasUsed = 1147,

        /// <summary>
        /// 商场未开启补贴或补贴为0
        /// </summary>
        [Description("商场未开启补贴或补贴为0")]
        AllowanceNotExsit = 1148,

        /// <summary>
        /// 补贴记录不存在
        /// </summary>
        [Description("补贴记录不存在")]
        AllowanceRecordNotExist = 1149,

        /// <summary>
        /// 补贴已过期
        /// </summary>
        [Description("补贴已过期")]
        AllowanceHasExpired = 1150,

        /// <summary>
        /// 该会员补贴未配置
        /// </summary>
        [Description("该会员补贴未配置")]
        AllowanceConfigNotExsit = 1151,
        #endregion

        #region 车场开放平台  1152-1171
        /// <summary>
        /// 车辆未在场内
        /// </summary>
        [Description("车辆未在场内")]
        CarIsNotIn = 1152,

        /// <summary>
        /// 车辆已在场内
        /// </summary>
        [Description("车辆已在场内")]
        CarIsAreadyIn = 1153,

        /// <summary>
        /// 无相关配置
        /// </summary>
        [Description("无相关配置")]
        NoConfigInfo = 1154,


        /// <summary>
        /// 该车主无会员信息
        /// </summary>
        [Description("该车主无会员信息")]
        NoMemberInfo = 1158,

        #endregion

        #region 绑车
        [Description("车辆重复绑定")]
        BindCarExist = 1155,

        [Description("车辆绑定达到上限")]
        BindCarLimit = 1156,
        #endregion

        /// <summary>
        /// 车场特殊错误弹窗处理
        /// </summary>
        [Description("车场特殊错误弹窗处理")]
        ParkError = 1157,


        /// <summary>
        /// 本日使用停车券数量已满
        /// </summary>
        [Description("本日使用停车券数量已满")]
        NotUseParkCoupon = 1159,

        /// <summary>
        /// 小票已存在
        /// </summary>
        [Description("小票已使用")]
        TicketExistError = 1160,

        /// <summary>
        /// 小票不存在
        /// </summary>
        [Description("小票不存在")]
        TicketNoExistError = 1161,

        /// <summary>
        /// 当月车辆绑定次数达到上限
        /// </summary>
        [Description("当月车辆绑定次数达到上限")]
        BindCarTimesLimitOfMonth = 1162,

        /// <summary>
        /// 订单已完成
        /// </summary>
        [Description("订单已完成")]
        ParkOrderCompleted = 1163,

        /// <summary>
        /// 本次使用停车券数量已满
        /// </summary>
        [Description("本次使用停车券数量已满")]
        NotUseParkCouponThisTime = 1164,
        
        /// <summary>
        /// 该车辆正在代扣中
        /// </summary>
        [Description("该车辆正在代扣中")]
        VehicleIsInPay = 1165,

        /// <summary>
        /// 停车场0元订单
        /// </summary>
        [Description("停车场0元订单")]
        ZeroOrder = 1166,

        /// <summary>
        /// 权限不足，无法使用
        /// </summary>
        [Description("权限不足，无法使用")]
        PermissionDenied = 1167,

        /// <summary>
        /// 不是车牌号
        /// </summary>
        [Description("不是车牌号")]
        PlateNoError = 1168,

        [Description("用户系统异常")]
        UseCenterError = 1169,

        /// <summary>
        /// 已达每日使用上限
        /// </summary>
        [Description("已达每日使用上限")]
        DayUseLimit =1170,

        #region 1200 - 1400 权益相关

        [Description("超出使用限制")]
        NotEnoughUse = 1200,

        [Description("权益不存在")]
        NotHasedItem = 1201,

        [Description("预算不足")]
        NoEnough = 1202,

        /// <summary>
        /// 已达每月使用上限
        /// </summary>
        [Description("已达每月使用上限")]
        MonthUseLimit = 1203,

        /// <summary>
        /// 已达每月车牌使用上限
        /// </summary>
        [Description("已达每月车牌使用上限")]
        MonthPlatNoLimit = 1204,

        /// <summary>
        /// 已达每日车牌使用上限
        /// </summary>
        [Description("已达每日车牌使用上限")]
        DayPlatNoLimit = 1205,

        #endregion

    }
}
