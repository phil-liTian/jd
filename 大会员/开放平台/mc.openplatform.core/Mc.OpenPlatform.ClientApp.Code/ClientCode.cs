using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Code
{
    /// <summary>
    /// 接口客户端代码
    /// </summary>
    [Description("接口客户端代码")]
    public enum ClientCode : int
    {
        #region 公用
        /// <summary>
        /// 接口超时
        /// </summary>
        [Description("接口超时")]
        Overtime = -2,
        /// <summary>
        /// 未知异常
        /// </summary>
        [Description("未知异常")]
        Error = -1,

        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Fail = 0,

        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 1,

        /// <summary>
        /// 参数异常
        /// </summary>
        [Description("参数异常")]
        ParamsError = 2,

        /// <summary>
        /// 重复提交数据
        /// </summary>
        [Description("重复提交数据")]
        RepeatSubmit = 3,

        /// <summary>
        /// 请填写完整信息
        /// </summary>
        [Description("请填写完整信息")]
        MessageIsNotFull = 4,

        /// <summary>
        /// 配置错误
        /// </summary>
        [Description("配置错误")]
        ConfigIsError = 5,

        /// <summary>
        /// 暂无数据
        /// </summary>
        [Description("暂无数据")]
        DataIsNull = 6,

        /// <summary>
        /// 开发者基础信息为空
        /// </summary>
        [Description("开发者基础信息为空")]
        BasicInfoIsNull = 7,

        #endregion

        #region 抽奖(11-19)
        /// <summary>
        /// 当前传入参数有误，请再次尝试
        /// </summary>
        [Description("当前传入参数有误，请再次尝试")]
        LotteryParamError = 11,
        /// <summary>
        /// 当前抽奖类型不存在
        /// </summary>
        [Description("当前抽奖类型不存在")]
        NotThisChanceType = 18,

        #endregion


        #region 商家错误码（20-30）
        /// <summary>
        /// 商家不存在或已冻结
        /// </summary>
        [Description("商家不存在或已冻结")]
        ShopDataIsNull = 20,
        /// <summary>
        /// 商家不存在
        /// </summary>
        [Description("商家不存在")]
        ShopIsNull = 21,
        /// <summary>
        /// 暂无数据
        /// </summary>
        [Description("商家已冻结")]
        ShopIsFreezed = 22,

        #endregion

        #region  商场(40-50)
        /// <summary>
        /// 商场名称已存在
        /// </summary>
        MallNameIsExist = 40,
        #endregion


        #region 消费积分（2101-2150）

        /// <summary>
        /// 消费记录已经积分
        /// </summary>
        [Description("消费记录已经积分")]
        ConsumeHasBonus = 2101,

        #endregion

        #region 接口平台异常(3001 - 4000)

        /// <summary>
        /// 没有权限
        /// </summary>
        [Description("没有权限")]
        NotPermission = 30001,

        /// <summary>
        /// 公钥错误
        /// </summary>
        [Description("公钥错误")]
        PublicKeyError = 30002,

        /// <summary>
        /// 时间戳错误
        /// </summary>
        [Description("时间戳错误")]
        TimeStampError = 30003,

        /// <summary>
        /// 签名字符串错误
        /// </summary>
        [Description("签名字符串错误")]
        SignError = 30004,

        /// <summary>
        /// 开发者处于非正常状态
        /// </summary>
        [Description("开发者处于非正常状态")]
        DeveloperFreezed = 30005,

        /// <summary>
        /// 你请求的接口不存在
        /// </summary>
        [Description("你请求的接口不存在")]
        APINotExistent = 30006,

        /// <summary>
        /// Ticket已经过期
        /// </summary>
        [Description("Ticket已经过期")]
        TicketExpired = 30007,

        /// <summary>
        /// 数据异常
        /// </summary>
        [Description("数据异常")]
        DataEroor = 30008,

        /// <summary>
        /// UserToken已经过期
        /// </summary>
        [Description("UserToken已经过期")]
        TokenExpired = 30009,

        /// <summary>
        /// 公钥已经过期
        /// </summary>
        [Description("公钥已经过期")]
        PublicKeyExpired = 30010,

        /// <summary>
        /// 应用不存在
        /// </summary>
        [Description("应用不存在或被禁用")]
        AppNotExistent = 30011,

        /// <summary>
        /// 应用未开始
        /// </summary>
        [Description("应用未开始")]
        AppNotStart = 30012,

        /// <summary>
        /// 应用已经过期
        /// </summary>
        [Description("应用已经过期")]
        AppExpired = 30013,

        /// <summary>
        /// UserToken错误
        /// </summary>
        [Description("UserToken错误")]
        TokenError = 30014,

        /// <summary>
        /// 操作成功，且重复提交
        /// </summary>
        [Description("之前已经提交过相同的数据，并且执行结果为成功")]
        RepeatSubmitToSuccess = 30015,

        /// <summary>
        /// 未开通线上会员卡
        /// </summary>
        [Description("未开通线上会员卡或已冻结")]
        NotMember = 30016,

        /// <summary>
        /// 用户不存在或者已经冻结
        /// </summary>
        [Description("用户不存在或者已经冻结")]
        UserIsNull = 30017,

        /// <summary>
        /// 会员卡开卡中
        /// </summary>
        [Description("会员卡开卡中")]
        UserInTheUpgrade = 30018,

        /// <summary>
        /// 会员卡开卡失败，请走人工流程进行开卡操作
        /// </summary>
        [Description("会员卡开卡失败，请走人工流程进行开卡操作")]
        UserUpgradeFail = 30019,

        /// <summary>
        /// 本次提交的数据中有重复的VCode
        /// </summary>
        [Description("本次提交的数据中有重复的VCode")]
        RepeatVCode = 30020,

        /// <summary>
        /// 本次提交的数据中有重复的TraceID
        /// </summary>
        [Description("本次提交的数据中有重复的TraceID")]
        RepeatTraceID = 30021,

        /// <summary>
        /// 该手机号已被注册
        /// </summary>
        [Description("该手机号已被注册")]
        UserPhoneIsRegistered = 30022,

        /// 猫酷商户ID错误
        /// </summary>
        [Description("猫酷商户ID错误")]
        McShopIDError = 30023,

        /// <summary>
        /// CRM商户ID错误
        /// </summary>
        [Description("CRM商户ID错误")]
        CrmShopIDError = 30024,

        /// <summary>
        /// 开发者商户ID错误
        /// </summary>
        [Description("开发者商户ID错误")]
        DevShopIDError = 30025,

        /// <summary>
        /// 请稍后再试
        /// </summary>
        [Description("请稍后再试")]
        TryAgainLater = 30026,

        /// <summary>
        /// 未开通影院第三方接口服务
        /// </summary>
        [Description("未开通影院第三方接口服务")]
        DisableThirdPartyAPI = 30028,

        /// <summary>
        /// 未找到车牌相关用户
        /// </summary>
        [Description("未找到车牌相关用户")]
        UserIsNullByPlateNo = 30029,

        /// <summary>
        /// 未找到相关车位信息
        /// </summary>
        [Description("未找到相关车位信息")]
        CarLocationIsNullByPlateNo = 30030,

        /// <summary>
        /// 未找到相关缴费信息
        /// </summary>
        [Description("未找到相关缴费信息")]
        ParkFeeIsNullByPlateNo = 30031,

        /// <summary>
        /// 追踪ID不能为空
        /// </summary>
        [Description("追踪ID不能为空")]
        TraceIDNotEmpty = 30032,

        /// <summary>
        /// 开发者不存在
        /// </summary>
        [Description("开发者不存在")]
        DeveloperNotExists = 30033,

        /// <summary>
        /// 当前开发者下的用户已存在于其它集团中
        /// </summary>
        [Description("当前开发者下的用户已存在于其它集团中")]
        UserPorjectIDDisagree = 30034,


        /// <summary>
        /// 相关消费积分数据不存在
        /// </summary>
        [Description("相关消费积分数据不存在")]
        ConsumeScoreRecordsNotExistInOpenPlatform = 30035,

        /// <summary>
        /// 相关消费积分数据不存在
        /// </summary>
        [Description("相关用户数据不存在")]
        UserNotExistInOpenPlatform = 30036,

        /// <summary>
        /// 追踪ID必须包含AppID | 30037
        /// </summary>
        [Description("追踪ID必须包含AppID")]
        TraceIDMustContainAppID = 30037,

        #endregion

        #region 卡券相关异常

        /// <summary>
        /// 券未领取，无法核销
        /// </summary>
        [Description("券未领取，无法核销")]
        NotReceive = 615,

        /// <summary>
        /// 券已经被核销过，无法再次核销
        /// </summary>
        [Description("券已经被核销过，无法再次核销")]
        Used = 616,

        /// <summary>
        /// 验证码不存在或已过期
        /// </summary>
        [Description("验证码不存在或已过期")]
        VCodeIsNullOrExpried = 624,

        /// <summary>
        /// 不在使用时间范围内
        /// </summary>
        [Description("不在使用时间范围内")]
        TimeIsYetToCome = 626,

        /// <summary>
        /// 当日领取库存不足
        /// </summary>
        [Description("当日领取库存不足")]
        EDGetInventoryShortage = 636,

        /// <summary>
        /// 用户领取库存不足
        /// </summary>
        [Description("用户领取库存不足")]
        UserGetInventoryShortage = 637,

        /// <summary>
        /// 已经领取过
        /// </summary>
        [Description("已经领取过")]
        CouponReceive = 638,

        /// <summary>
        /// 商户编号错误
        /// </summary>
        [Description("商户编号错误")]
        ShopCodeError = 661,

        /// <summary>
        /// 券码错误
        /// </summary>
        [Description("券码错误")]
        VCodeError = 664,

        /// <summary>
        /// 投放ID错误
        /// </summary>
        [Description("投放ID错误")]
        PICMIDError = 673,

        #endregion

        #region 退货退积分

        /// <summary>
        /// 需要补消费积分差值
        /// </summary>
        [Description("需要补消费积分差值")]
        BonusNeedDifference = 3103,

        /// <summary>
        /// 消费已参与满赠
        /// </summary>
        [Description("消费已参与满赠")]
        ConBonusExistFullGift = 3106,

        #endregion

        #region 车场
        /// <summary>
        /// 车场不存在
        /// </summary>
        [Description("车场不存在")]
        ParkNotExsit = 1101,

        /// <summary>
        /// 订单不存在
        /// </summary>
        [Description("订单不存在")]
        OrderNotExist = 1124,

        /// <summary>
        /// 存在待支付订单
        /// </summary>
        [Description("存在待支付订单")]
        WaitPayOrderExist = 1129,

        /// <summary>
        /// 需要重新下单
        /// </summary>
        [Description("需要重新下单")]
        NeedCreateOrderAgain = 1131,
        /// <summary>
        /// 车辆未在场内
        /// </summary>
        [Description("车辆未在场内")]
        CarIsNotIn = 1152,
        /// <summary>
        /// 订单已完成
        /// </summary>
        [Description("订单已完成")]
        ParkOrderCompleted = 1163,
        /// <summary>
        /// 该车辆正在代扣中
        /// </summary>
        [Description("该车辆正在代扣中")]
        VehicleIsInPay = 1165,
        #endregion

        #region 人脸识别 (9401 - 9600)
        /// <summary>
        /// 没有找到绑定用户
        /// </summary>
        [Description("没有找到绑定用户")]
        BindUserIsNullForFace = 9401,
        /// <summary>
        /// 用户已绑定
        /// </summary>
        [Description("用户已绑定")]
        UserIsBindForFace = 9402,
        /// <summary>
        /// 人脸已绑定
        /// </summary>
        [Description("人脸已绑定")]
        FaceIsBindForFace = 9403,
        #endregion

        

    }
}
