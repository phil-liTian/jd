using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Code
{
    /// <summary>
    /// 范围：9201 - 9400
    /// </summary>
    public enum CodeEnum
    {
        /// <summary>
        /// 未知异常 | -1
        /// </summary>
        [Description("未知异常")]
        Error = -1,
        /// <summary>
        /// 失败 | 0
        /// </summary>
        [Description("失败")]
        Fail = 0,
        /// <summary>
        /// 成功 | 1
        /// </summary>
        [Description("成功")]
        Success = 1,
        /// <summary>
        /// 参数异常 | 2
        /// </summary>
        [Description("参数异常")]
        ParamsError = 2,
        /// <summary>
        /// 重复提交数据 | 3
        /// </summary>
        [Description("重复提交数据")]
        RepeatSubmit = 3,
        /// <summary>
        /// 请填写完整信息 | 4
        /// </summary>
        [Description("请填写完整信息")]
        MessageIsNotFull = 4,
        /// <summary>
        /// 配置错误 | 5
        /// </summary>
        [Description("配置错误")]
        ConfigIsError = 5,
        /// <summary>
        /// 暂无数据 | 6
        /// </summary>
        [Description("暂无数据")]
        DataIsNull = 6,
        /// <summary>
        /// 接口超时 | 7
        /// </summary>
        [Description("接口超时")]
        TimeOut = 7,
        /// <summary>
        /// 订单已经被其他用户使用 | 8
        /// </summary>
        [Description("订单已经被其他用户使用")]
        OrderIsUsedByOtherUsers = 8,
        /// <summary>
        /// 单据执行中 | 9
        /// </summary>
        [Description("单据执行中")]
        OrderIsProcess = 9,

        /// <summary>
        /// 数据异常，请联系系统管理员 | 9201
        /// </summary>
        [Description("数据异常，请稍后重试")]
        DataIsError = 9201,

        /// <summary>
        /// 已存在待支付的订单 | 9202
        /// </summary>
        [Description("您已经有待支付的订单，请勿重复提交")]
        ExistUnPayOrder = 9202,

        /// <summary>
        /// 订单正在处理中，请勿重复操作 | 9203
        /// </summary>
        [Description("订单正在处理中，请勿重复操作")]
        OrderProcessing = 9203,

        /// <summary>
        /// 抱歉，您的付费会员已冻结 | 9204
        /// </summary>
        [Description("抱歉，您的付费会员已冻结")]
        MemberPlusFreeze = 9204,

        /// <summary>
        /// 抱歉，您的订单生成失败，请重试或联系系统管理员 | 9205
        /// </summary>
        [Description("抱歉，您的订单生成失败，请重试或联系系统管理员")]
        OrderCreateFail = 9205,

        /// <summary>
        /// 会员有效期大于{设置的天数}天，不可续费 | 9206
        /// </summary>
        [Description("会员有效期大于{0}天，不可续费")]
        RebuyDayBeforeExpiredDissatisfy = 9206,

        /// <summary>
        /// 生效/过期 时间已变更，请刷新页面后重新确认 | 9207
        /// </summary>
        [Description("生效/过期 时间已变更，请刷新页面后重新确认")]
        OrderValiDateChanged = 9207,

        /// <summary>
        /// 未找到对应会员权益 | 9208
        /// </summary>
        [Description("未找到对应会员权益")]
        MemberPlusPrivilegeIsNull = 9208,

        /// <summary>
        /// 发放权益记录不处于付费会员的生命周期中 | 9209
        /// </summary>
        [Description("发放权益记录不处于付费会员的生命周期中")]
        PrivilegeRecordNotInTime = 9209,

        /// <summary>
        /// 未找到付费会员信息 | 9210
        /// </summary>
        [Description("未找到付费会员信息")]
        MemberPlusNotFound = 9210,

        /// <summary>
        /// 权益类型不匹配 | 9212
        /// </summary>
        [Description("权益类型不匹配")]
        PrivilegeTypeNotMatching = 9212,

        /// <summary>
        /// 身份验证未通过 | 9213
        /// </summary>
        [Description("身份验证未通过")]
        CheckIDCardNotPass = 9213,

        /// <summary>
        /// 抱歉，当前订单已关闭，请您重新返回购买 | 9214
        /// </summary>
        [Description("抱歉，当前订单已关闭，请您重新返回购买")]
        OrderIsClose = 9214,

        /// <summary>
        /// 抱歉，购买次数不足 | 9215
        /// </summary>
        [Description("抱歉，购买次数不足")]
        CountLimit = 9215,

        /// <summary>
        /// 抱歉，改规格仅限初次开通购买 | 9216
        /// </summary>
        [Description("抱歉，该规格仅限初次开通购买")]
        FirstJoinLimit = 9216,

        /// <summary>
        /// 抱歉，该规格仅限续费购买 | 9217
        /// </summary>
        [Description("抱歉，该规格仅限续费购买")]
        RenewLimit = 9217,

        /// <summary>
        /// 抱歉，该规格基础信息已变更，请返回页面，刷新重试 | 9218
        /// </summary>
        [Description("抱歉，该规格基础信息已变更，请返回页面，刷新重试")]
        PriceSpecModified = 9218,

        /// <summary>
        /// 请输入兑换码 | 9219
        /// </summary>
        [Description("请输入兑换码")]
        RedeemCodeIsNull = 9219,

        /// <summary>
        /// 此兑换码不存在或已被兑换 | 9220
        /// </summary>
        [Description("此兑换码不存在或已被兑换")]
        RedeemCodeNotExistOrRedeemed = 9220,

        /// <summary>
        /// 抱歉，兑换失败，请联系管理员 | 9221
        /// </summary>
        [Description("抱歉，处理失败，请联系管理员")]
        ReleasedFailed = 9221,

        /// <summary>
        /// 此规格对应卡级不存在或无效卡级 | 9222
        /// </summary>
        [Description("此规格对应卡级不存在或无效卡级")]
        CardLevelIsNullOrNotActive = 9222,

        /// <summary>
        /// 不支持切换卡级 | 9223
        /// </summary>
        [Description("不支持切换卡级")]
        NotSupportExchangeCard = 9223,

        /// <summary>
        /// 卡有效期大于{设置的天数}天，不支持购买此卡 | 9224
        /// </summary>
        [Description("卡有效期大于{0}天，不支持购买此卡")]
        NowExchangeCardUnderPeriod = 9224,

        /// <summary>
        /// 抱歉，该规格不支持{0}购买 | 9225
        /// </summary>
        [Description("抱歉，该规格不支持{0}购买")]
        NotSupportSaleScopeLimit = 9225,

        /// <summary>
        /// 抱歉，不支持续费 | 9226
        /// </summary>
        [Description("抱歉，不支持续费")]
        NotAllowRenew = 9226,

        /// <summary>
        /// 已超过总共可购买次数 | 9227
        /// </summary>
        [Description("已超过总共可购买次数")]
        SumCountLimit = 9227,

        /// <summary>
        /// 该订单当前不支持退款 | 9228
        /// </summary>
        [Description("该订单当前不支持退款")]
        OrderCanNotRefund = 9228,

        /// <summary>
        /// 当前退款正在处理，无法购买 | 9229
        /// </summary>
        [Description("当前退款正在处理，无法购买")]
        OrderRefundingAndCanNotBuy = 9229,

        /// <summary>
        /// 当前付费会员所处状态不支持退款 | 9230
        /// </summary>
        [Description("当前付费会员所处状态不支持退款")]
        MemberCanNotRefund = 9230,

        /// <summary>
        /// 券优惠配置不存在 | 9240
        /// </summary>
        [Description("付费会员券优惠配置不存在")]
        ActivityCouponSetNone = 9240,

        /// <summary>
        /// 优惠核心配置不存在 | 9241
        /// </summary>
        [Description("优惠核心配置不存在")]
        ParkDiscountConfigNone = 9241,

        // <summary>
        /// 本日使用券数量已满 | 9242
        /// </summary>
        [Description("本日使用券数量已满")]
        NotUseCoupon = 9242,
    }
}
