package com.jd.mallcoo.cardvoucher.coupon.clientcode;


import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 接口客户端代码
 */
public enum ApiClientCode implements CommonEnum {

    // region 基础Code

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 未知
     */
    Unknown(-1, "未知"),

    /**
     * 成功
     */
    Success(1, "成功"),

    /**
     * 失败
     */
    Failure(2, "失败"),

    /**
     * 参数错误
     */
    ParamError(3, "参数错误"),

    /**
     * 暂无数据
     */
    DataIsNull(6, "暂无数据"),

    /**
     * 数据异常，请联系开发人员
     */
    DataError(7, "数据异常，请联系开发人员"),

    /**
     * 数据太多，超出限制数量
     */
    DataOverflow(8, "数据太多，超出限制数量"),

    /**
     * 超出每页限制的最大获取条数
     */
    PageSizeOut(9, "超出每页限制的最大获取条数"),

    // endregion

    // region 券通用Code (601 - 800)

    /**
     * 券未领取，无法核销
     */
    NotReceive(615, "券未领取，无法核销"),

    /**
     * 券已经被核销过，无法再次核销
     */
    Used(616, "券已经被核销过，无法再次核销"),

    /**
     * 已过期
     */
    Expire(617, "已过期"),

    /**
     * 数据导入成功，库存修改失败
     */
    ImportSuccessStoreCountUpdateFailure(619, "数据导入成功，库存修改失败"),

    /**
     * 验证码不存在或已过期
     */
    VCodeIsNullOrExpried(624, "验证码不存在或已过期"),

    /**
     * 库存不够
     */
    StockNotEnough(625, "库存不够"),

    /**
     * 不在使用时间范围内
     */
    NotWithinTheTimeOfUse(626, "不在使用时间范围内"),

    /**
     * 核销口令错误
     */
    VerifyPasswordError(633, "核销口令错误"),

    /**
     * 未启用口令核销功能
     */
    VerifyPasswordDisable(634, "未启用口令核销功能"),

    /**
     * 已达到当日领取上限
     */
    EDGetInventoryShortage(636, "已达到当日领取上限"),

    /**
     * 已达到该用户领取上限
     */
    UserGetInventoryShortage(637, "已达到该用户领取上限"),

    /**
     * 已经领取过
     */
    CouponReceive(638, "已经领取过"),

    /**
     * 核销商户错误
     */
    UseShopError(641, "核销商户错误"),

    /**
     * 当前券已经被删除
     */
    CouponDelete(642, "当前券已经被删除"),

    /**
     * 获取微信公众号临时二维码失败，请重试
     */
    GetWXQrCodeFailure(645, "获取微信公众号临时二维码失败，请重试"),

    /**
     * 含有非正常状态的券
     */
    HasExecpCoupon(649, "含有非正常状态的券"),

    /**
     * 含有不可退的券
     */
    NotCancelCoupon(650, "含有不可退的券"),

    /**
     * 撤销状态修改失败
     */
    CouponCancelError(651, "撤销状态修改失败"),

    /**
     * 撤销库存还原失败
     */
    CouponStockCancelError(652, "撤销库存还原失败"),

    /**
     * 团购撤销数量还原失败
     */
    CouponCancelCountError(653, "撤销数量还原失败"),

    /**
     * 商户编号错误
     */
    ShopCodeError(661, "商户编号错误"),

    /**
     * 核销商户不能为空，此券为商户券如果需要核销则必须传入商户标识
     */
    VerificationShopNotEmpty(662, "核销商户不能为空，此券为商户券如果需要核销则必须传入商户标识"),

    /**
     * 不允许撤销核销
     */
    NotAllowCancelRecord(666, "不允许撤销核销"),

    /**
     * 超出撤销核销时间限制
     */
    GtAllowRevokeHours(667, "超出撤销核销时间限制"),

    /**
     * 已达撤销核销次数上限
     */
    GtAllowRevokeCount(668, "已达撤销核销次数上限"),

    /**
     * 二维码已经失效
     */
    QrCodeIsInvalid(669, "二维码已经失效"),

    /**
     * 更新券当日领取库存失败
     */
    UpdateEDGetFailure(670, "更新券当日领取库存失败"),

    /**
     * 更新券每人领取库存失败
     */
    UpdateEPGetFailure(671, "更新券每人领取库存失败"),

    /**
     * 当前券已经被冻结
     */
    CouponFreezed(672, "当前券已经被冻结"),

    /**
     * 当前券已经撤销核销过
     */
    CancelCouponAgain(673, "当前券已经撤销领取过"),

    /**
     * 当前冻结已经被用于指定用户发券
     */
    FrozenEntityIsUsed(674, "当前冻结已经被用于指定用户发券"),

    /**
     * 更新券每人每日领取库存失败
     */
    UpdateEPEDGetFailure(675, "更新券每人每日领取库存失败"),

    /**
     * 已达到该用户在当日的领取上限
     */
    UserEDGetInventoryShortage(676, "已达到该用户在当日的领取上限"),

    /**
     * 当前券已处于冻结或解冻状态
     */
    CouponIsFreezeAndThaw(677, "当前券已处于%s状态"),

    /**
     * 不支持的业务核销渠道
     */
    UseChangeChannelError(678, "不支持的业务核销渠道"),

    /**
     * 不支持商场业务和集团业务一起操作
     */
    MallWithGroupError(679, "不支持商场业务和集团业务一起操作"),

    /**
     * 订单金额未达到使用要求
     */
    UseOrderAmountError(680, "订单金额未达到使用要求"),

    /**
     * 用户状态异常
     */
    UseUserStatusError(681, "用户状态异常"),

    // endregion

    // region 券接口异常 (7001 - 8000)

    /**
     * 新增券报错，可能是(TraceID)触碰到唯一索引
     */
    AddCouponFailure(7001, "新增券报错，可能是(TraceID)触碰到唯一索引"),

    /**
     * 券核销时，部分(全部)传入的券码与系统中的不匹配
     */
    ParamError_Use(7002, "券核销时，部分(全部)传入的券码与系统中的不匹配"),

    /**
     * 部分成功的失败
     */
    PartOfTheSuccessOfTheFailure(7003, "部分成功的失败"),

    /**
     * 券使用状态异常无法核销
     */
    UseStateException(7004, "券使用状态异常无法核销"),

    /**
     * 券核销失败
     */
    UseFailure(7005, "券核销失败"),

    /**
     * 券状态异常无法核销
     */
    StateException(7006, "券状态异常无法核销"),

    /**
     * 券尚未使用，无法进行撤销核销操作
     */
    StateNotUseException(7007, "券尚未使用，无法进行撤销核销操作"),

    /**
     * 券未正确生成券码
     */
    CouponGeneralVCodeFail(7050, "未正确生成券码"),

    /**
     * 保存券数据失败
     */
    SaveCouponFail(7051, "保存券数据失败"),

    /**
     * 该券为商场券,商家不能核销
     */
    ShopCannotUseMallCoupon(7500, "该券为商场券,商家不能核销"),

    /**
     * 该商户没有权限核销当前券
     */
    ShopCannotUseThisCoupon(7501, "该商户没有权限核销当前券"),

    /**
     * 没有可以核销此券的商户
     */
    ShopIsNull(7502, "没有可以核销此券的商户"),

    /**
     * 卡券和商场不匹配
     */
    MallAndCouponNotMatched(7503, "卡券和商场不匹配"),

    /**
     * 没有找到商场的卡券系统配置
     */
    CouponConfigIsNull(7504, "没有找到商场的卡券系统配置"),

    /**
     * 非第三方券模板无法导入第三方券码
     */
    NotThirdPartyCouponCanNotImportThirdVCode(7505, "非第三方券模板无法导入第三方券码"),

    /**
     * 开放平台不支持核销停车券类型
     */
    OpenAPICanNotUseParkingTicket(7506, "开放平台不支持核销停车券类型"),

    /**
     * 券转赠已被领取
     */
    DonationReceived(7507, "券转赠已被领取"),

    /**
     * 数据处理中，请勿重复操作
     */
    DataProcessing(7508, "数据处理中，请勿重复操作"),

    /**
     * 券不支持转赠
     */
    DoNotSupportDonation(7509, "券不支持转赠"),

    /**
     * 券已达到转赠次数上限
     */
    DonationCountToMax(7510, "券已达到转赠次数上限");

    // endregion

    // region 券中心接口异常（7100 - 7400）
    // 此区域暂无定义
    // endregion

    private final int code;
    private final String desc;

    ApiClientCode(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }

    /**
     * 根据code获取枚举
     *
     * @param code 枚举code
     * @return 枚举实例
     */
    public static ApiClientCode getEnum(int code) {
        for (ApiClientCode item : values()) {
            if (item.getCode() == code) {
                return item;
            }
        }
        return null;
    }
}
