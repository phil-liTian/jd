using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ClientCode
{
    /// <summary>
    /// 接口客户端代码
    /// </summary>
    [Description("接口客户端代码")]
    public enum APIClientCode : int
    {
        #region 基础Code

        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 未知
        /// </summary>
        [Description("未知")]
        Unknown = -1,

        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 1,

        /// <summary>
        /// 失败
        /// </summary>
        [Description("失败")]
        Failure = 2,

        /// <summary>
        /// 参数错误
        /// </summary>
        [Description("参数错误")]
        ParamError = 3,

        /// <summary>
        /// 暂无数据
        /// </summary>
        [Description("暂无数据")]
        DataIsNull = 6,

        /// <summary>
        /// 数据异常，请联系开发人员
        /// </summary>
        [Description("数据异常，请联系开发人员")]
        DataError = 7,

        /// <summary>
        /// 数据太多，超出限制数量
        /// </summary>
        [Description("数据太多，超出限制数量")]
        DataOverflow = 8,

        /// <summary>
        /// 超出每页限制的最大获取条数
        /// </summary>
        [Description("超出每页限制的最大获取条数")]
        PageSizeOut = 9,

        /// <summary>
        /// 参数为空
        /// </summary>
        [Description("参数为空")]
        ParamIsNull = 10,

        /// <summary>
        /// 操作过于频繁
        /// </summary>
        [Description("操作过于频繁")]
        OperationTooFrequent=11,

        #endregion

        #region 券通用Code (601 - 800)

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
        /// 已过期
        /// </summary>
        [Description("已过期")]
        Expire = 617,

        /// <summary>
        /// 数据导入成功，库存修改失败
        /// </summary>
        [Description("数据导入成功，库存修改失败")]
        ImportSuccessStoreCountUpdateFailure = 619,

        /// <summary>
        /// 验证码不存在或已过期
        /// </summary>
        [Description("验证码不存在或已过期")]
        VCodeIsNullOrExpried = 624,

        /// <summary>
        /// 库存不够
        /// </summary>
        [Description("库存不够")]
        StockNotEnough = 625,

        /// <summary>
        /// 不在使用时间范围内
        /// </summary>
        [Description("不在使用时间范围内")]
        NotWithinTheTimeOfUse = 626,

        /// <summary>
        /// 核销口令错误
        /// </summary>
        [Description("核销口令错误")]
        VerifyPasswordError = 633,

        /// <summary>
        /// 未启用口令核销功能
        /// </summary>
        [Description("未启用口令核销功能")]
        VerifyPasswordDisable = 634,

        /// <summary>
        /// 已达到当日领取上限
        /// </summary>
        [Description("已达到当日领取上限")]
        EDGetInventoryShortage = 636,

        /// <summary>
        /// 已达到该用户领取上限
        /// </summary>
        [Description("已达到该用户领取上限")]
        UserGetInventoryShortage = 637,

        /// <summary>
        /// 已经领取过
        /// </summary>
        [Description("已经领取过")]
        CouponReceive = 638,

        /// <summary>
        /// 核销商户错误
        /// </summary>
        [Description("核销商户错误")]
        UseShopError = 641,

        /// <summary>
        /// 当前券已经被删除
        /// </summary>
        [Description("当前券已经被删除")]
        CouponDelete = 642,

        /// <summary>
        /// 获取微信公众号临时二维码失败，请重试
        /// </summary>
        [Description("获取微信公众号临时二维码失败，请重试")]
        GetWXQrCodeFailure = 645,

        /// <summary>
        /// 含有非正常状态的券
        /// </summary>
        [Description("含有非正常状态的券")]
        HasExecpCoupon = 649,

        /// <summary>
        /// 含有不可退的券
        /// </summary>
        [Description("含有不可退的券")]
        NotCancelCoupon = 650,

        /// <summary>
        /// 撤销状态修改失败
        /// </summary>
        [Description("撤销状态修改失败")]
        CouponCancelError = 651,

        /// <summary>
        /// 撤销库存还原失败
        /// </summary>
        [Description("撤销库存还原失败")]
        CouponStockCancelError = 652,

        /// <summary>
        /// 团购撤销数量还原失败
        /// </summary>
        [Description("撤销数量还原失败")]
        CouponCancelCountError = 653,

        /// <summary>
        /// 商户编号错误
        /// </summary>
        [Description("商户编号错误")]
        ShopCodeError = 661,

        /// <summary>
        /// 核销商户不能为空，此券为商户券如果需要核销则必须传入商户标识
        /// </summary>
        [Description("核销商户不能为空，此券为商户券如果需要核销则必须传入商户标识")]
        VerificationShopNotEmpty = 662,

        /// <summary>
        /// 不允许撤销核销
        /// </summary>
        [Description("不允许撤销核销")]
        NotAllowCancelRecord = 666,

        /// <summary>
        /// 超出撤销核销时间限制
        /// </summary>
        [Description("超出撤销核销时间限制")]
        GtAllowRevokeHours = 667,

        /// <summary>
        /// 已达撤销核销次数上限
        /// </summary>
        [Description("已达撤销核销次数上限")]
        GtAllowRevokeCount = 668,

        /// <summary>
        /// 二维码已经失效
        /// </summary>
        [Description("二维码已经失效")]
        QrCodeIsInvalid = 669,

        /// <summary>
        /// 更新券当日领取库存失败
        /// </summary>
        [Description("更新券当日领取库存失败")]
        UpdateEDGetFailure = 670,

        /// <summary>
        /// 更新券每人领取库存失败
        /// </summary>
        [Description("更新券每人领取库存失败")]
        UpdateEPGetFailure = 671,

        /// <summary>
        /// 当前券已经被冻结
        /// </summary>
        [Description("当前券已经被冻结")]
        CouponFreezed = 672,

        /// <summary>
        /// 当前券已经撤销核销过
        /// </summary>
        [Description("当前券已经撤销领取过")]
        CancelCouponAgain = 673,

        /// <summary>
        /// 当前冻结已经被用于指定用户发券
        /// </summary>
        [Description("当前冻结已经被用于指定用户发券")]
        FrozenEntityIsUsed = 674,

        /// <summary>
        /// 更新券每人每日领取库存失败
        /// </summary>
        [Description("更新券每人每日领取库存失败")]
        UpdateEPEDGetFailure = 675,

        /// <summary>
        /// 已达到该用户在当日的领取上限
        /// </summary>
        [Description("已达到该用户在当日的领取上限")]
        UserEDGetInventoryShortage = 676,

        /// <summary>
        /// 当前券已处于冻结或解冻状态 | 677
        /// </summary>
        [Description("当前券已处于{0}状态")]
        CouponIsFreezeAndThaw = 677,

        /// <summary>
        /// 不支持的业务核销渠道 | 678
        /// </summary>
        [Description("不支持的业务核销渠道")]
        UseChangeChannelError = 678,

        /// <summary>
        /// 超过最晚领取时间 | 670
        /// </summary>
        [Description("超过最晚领取时间")]
        ReceiveOverTime = 670,

        /// <summary>
        /// 仅限会员领取 | 680
        /// </summary>
        [Description("仅限会员领取")]
        ReceiveIsAllowMember = 680,

        /// <summary>
        /// 会员卡级不符 | 681
        /// </summary>
        [Description("会员卡级不符")]
        ReceiveIsAllowAppointMemberLevel = 681,

        #endregion

        #region 券接口异常 (7001 - 8000)

        /// <summary>
        /// 新增券报错，可能是(TraceID)触碰到唯一索引
        /// </summary>
        [Description("新增券报错，可能是(TraceID)触碰到唯一索引")]
        AddCouponFailure = 7001,

        /// <summary>
        /// 券核销时，部分(全部)传入的券码与系统中的不匹配
        /// </summary>
        [Description("券核销时，部分(全部)传入的券码与系统中的不匹配")]
        ParamError_Use = 7002,

        /// <summary>
        /// 部分成功的失败
        /// </summary>
        [Description("部分成功的失败")]
        PartOfTheSuccessOfTheFailure = 7003,

        /// <summary>
        /// 券使用状态异常无法核销
        /// </summary>
        [Description("券使用状态异常无法核销")]
        UseStateException = 7004,

        /// <summary>
        /// 券核销失败
        /// </summary>
        [Description("券核销失败")]
        UseFailure = 7005,

        /// <summary>
        /// 券状态异常无法核销
        /// </summary>
        [Description("券状态异常无法核销")]
        StateException = 7006,

        /// <summary>
        /// 券尚未使用，无法进行撤销核销操作
        /// </summary>
        [Description("券尚未使用，无法进行撤销核销操作")]
        StateNotUseException = 7007,

        /// <summary>
        /// 该券为商场券,商家不能核销
        /// </summary>
        [Description("该券为商场券,商家不能核销")]
        ShopCannotUseMallCoupon = 7500,

        /// <summary>
        /// 该商户没有权限核销当前券
        /// </summary>
        [Description("该商户没有权限核销当前券")]
        ShopCannotUseThisCoupon = 7501,

        /// <summary>
        /// 没有可以核销此券的商户
        /// </summary>
        [Description("没有可以核销此券的商户")]
        ShopIsNull = 7502,

        /// <summary>
        /// 卡券和商场不匹配
        /// </summary>
        [Description("卡券和商场不匹配")]
        MallAndCouponNotMatched = 7503,

        /// <summary>
        /// 没有找到商场的卡券系统配置
        /// </summary>
        [Description("没有找到商场的卡券系统配置")]
        CouponConfigIsNull = 7504,

        /// <summary>
        /// 非第三方券规则无法导入第三方券码
        /// </summary>
        [Description("非第三方券规则无法导入第三方券码")]
        NotThirdPartyCouponCanNotImportThirdVCode = 7505,

        /// <summary>
        /// 开放平台不支持核销停车券类型 | 7506
        /// </summary>
        [Description("开放平台不支持核销停车券类型")]
        OpenAPICanNotUseParkingTicket = 7506,


        #endregion

        /// <summary>
        /// 参数中商场Id必须大于0 | 901
        /// </summary>
        [Description("参数中商场Id必须大于0")]
        MallIdError = 901,

        /// <summary>
        /// 参数中缺少商户数据或者商户Id错误 | 902
        /// </summary>
        [Description("参数中缺少商户Id错误")]
        JoinShopError = 902,

        /// <summary>
        /// 参数中缺少券数据或者券规则Id错误 | 903
        /// </summary>
        [Description("参数中缺少券数据或者券规则Id错误")]
        CardVoucherRuleError = 903,

        /// <summary>
        /// 参数中券的投放量必须大于0 | 904
        /// </summary>
        [Description("参数中券的投放量必须大于0")]
        CardVoucherStoreCountError = 904,

        /// <summary>
        /// 参数中券的每人最多领取必须大于0 | 905
        /// </summary>
        [Description("参数中券的每人最多领取必须大于0")]
        CardVoucherEPMaxError = 905,

        /// <summary>
        /// 卡券投放时候出现错误 | 906
        /// </summary>
        [Description("卡券投放时候出现错误")]
        CardVouncherPutInError = 906,

        /// <summary>
        /// 主动发券数据异常，找不到数据  | 907
        /// </summary>
        [Description(" 主动发券数据异常，找不到数据")]
        CatSendCouponDataError = 907,

        /// <summary>
        /// 库存值不能大于999999999 | 908
        /// </summary>
        [Description(" 库存值不能大于999999999")]
        CardVoucherStoreCountBig = 908,

        /// <summary>
        /// 主动发券数据异常，PCMID无效 | 909
        /// </summary>
        [Description(" 主动发券数据异常，PCMID无效")]
        CatSendCouponPCMIDError = 909,

        /// <summary>
        /// 库存回滚时候，出现错误 | 910
        /// </summary>
        [Description("库存回滚时候，出现错误")]
        CatSendCouponRollbackError = 910,

        /// <summary>
        /// 投放出现错误，库存回滚成功，请重新投放
        /// </summary>
        [Description("投放出现错误，库存回滚成功，请重新投放")]
        CardVoucherRollbackSuccess = 911,

        /// <summary>
        /// 券规则ID：{0}错误，不存在 | 912
        /// </summary>
        [Description("券规则ID：{0}错误，不存在")]
        CardVoucherRuleIDDataError = 912,

        /// <summary>
        /// 商户ID：{0}错误，不存在 | 913
        /// </summary>
        [Description("商户ID：{0}错误，不存在")]
        ShopDataError = 913,

        /// <summary>
        /// 当前券码已被其他人领取，您无法再次领取
        /// </summary>
        [Description("当前券码已被其他人领取，您无法再次领取")]
        AnotherUserReceive = 914,

        #region PageConfig 1100-1200

        /// <summary>
        /// banner并未配置
        /// </summary>
        [Description("banner并未配置")]
        BannerNotSet = 1100,

        #endregion
    }
}
