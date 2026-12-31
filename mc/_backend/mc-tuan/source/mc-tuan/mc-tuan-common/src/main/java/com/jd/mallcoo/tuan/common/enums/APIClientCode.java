package com.jd.mallcoo.tuan.common.enums;

public enum APIClientCode implements CommonEnum {
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),
    Unknown(-1, "未知"),
    Success(1, "成功"),
    Failure(2, "失败"),
    ParamError(3, "参数错误"),
    DataIsNull(6, "暂无数据"),
    DataError(7, "数据异常，请联系开发人员"),
    DataOverflow(8, "数据太多，超出限制数量"),
    PageSizeOut(9, "超出每页限制的最大获取条数"),
    RepeatSubmit(10, "重复提交数据"),
    HttpTimeOut(30, "http调用超时"),
    NotReceive(615, "券未领取，无法核销"),
    Used(616, "券已经被核销过，无法再次核销"),
    Expire(617, "已过期"),
    ImportSuccessStoreCountUpdateFailure(619, "数据导入成功，库存修改失败"),
    VCodeIsNullOrExpried(624, "验证码不存在或已过期"),
    StockNotEnough(625, "库存不够"),
    NotWithinTheTimeOfUse(626, "不在使用时间范围内"),
    VerifyPasswordError(633, "核销口令错误"),
    VerifyPasswordDisable(634, "未启用口令核销功能"),
    EDGetInventoryShortage(636, "已达到当日领取上限"),
    UserGetInventoryShortage(637, "已达到该用户领取上限"),
    CouponReceive(638, "已经领取过"),
    UseShopError(641, "核销商户错误"),
    CouponDelete(642, "当前券已经被删除"),
    GetWXQrCodeFailure(645, "获取微信公众号临时二维码失败，请重试"),
    HasExecpCoupon(649, "含有非正常状态的券"),
    NotCancelCoupon(650, "含有不可退的券"),
    CouponCancelError(651, "撤销状态修改失败"),
    CouponStockCancelError(652, "撤销库存还原失败"),
    CouponCancelCountError(653, "撤销数量还原失败"),
    TraceIDNotEmpty(654, "追踪ID不能为空"),
    TitleNotEmpty(656, "标题不能为空,请先输入标题"),
    PutInCouponNotEmpty(657, "请选择至少一张券进行投放"),
    StockNotEmpty(658, "库存不能为空"),
    FileTemplateError(660, "数据模板错误"),
    ShopCodeError(661, "商户编号错误"),
    VerificationShopNotEmpty(662, "核销商户不能为空，此券为商户券如果需要核销则必须传入商户标识"),
    VCodeError(664, "券码错误"),
    NotVerification(665, "券状态异常无法核销"),
    NotAllowCancelRecord(666, "不允许撤销核销"),
    GtAllowRevokeHours(667, "超出撤销核销时间限制"),
    GtAllowRevokeCount(668, "已达撤销核销次数上限"),
    QrCodeIsInvalid(669, "二维码已经失效"),
    UpdateEDGetFailure(670, "更新券当日领取库存失败"),
    UpdateEPGetFailure(671, "更新券每人领取库存失败"),
    CouponFreezed(672, "当前券已经被冻结"),
    CancelCouponAgain(673, "当前券已经撤销领取过"),
    FrozenEntityIsUsed(674, "当前冻结已经被用于指定用户发券"),
    UpdateEPEDGetFailure(675, "更新券每人每日领取库存失败"),
    UserEDGetInventoryShortage(676, "已达到该用户在当日的领取上限"),
    CouponIsFreezeAndThaw(677, "当前券已处于{0}状态"),
    UseChangeChannelError(678, "不支持的业务核销渠道"),
    MallWithGroupError(679, "不支持商场业务和集团业务一起操作"),
    AddCouponFailure(7001, "新增券报错，可能是(TraceID)触碰到唯一索引"),
    ParamError_Use(7002, "券核销时，部分(全部)传入的券码与系统中的不匹配"),
    PartOfTheSuccessOfTheFailure(7003, "部分成功的失败"),
    UseStateException(7004, "券使用状态异常无法核销"),
    UseFailure(7005, "券核销失败"),
    StateException(7006, "券状态异常无法核销"),
    StateNotUseException(7007, "券尚未使用，无法进行撤销核销操作"),
    NotSupportAbility(7010, "不支持的能力"),
    PlatformSendFail(7011, "渠道发券失败"),
    CouponGeneralVCodeFail(7050, "未正确生成券码"),
    SaveCouponFail(7051, "保存券数据失败"),
    ShopCannotUseMallCoupon(7500, "该券为商场券,商家不能核销"),
    ShopCannotUseThisCoupon(7501, "该商户没有权限核销当前券"),
    ShopIsNull(7502, "没有可以核销此券的商户"),
    MallAndCouponNotMatched(7503, "卡券和商场不匹配"),
    CouponConfigIsNull(7504, "没有找到商场的卡券系统配置"),
    NotThirdPartyCouponCanNotImportThirdVCode(7505, "非第三方券模板无法导入第三方券码"),
    OpenAPICanNotUseParkingTicket(7506, "开放平台不支持核销停车券类型");

    private final int code;
    private final String desc;

    APIClientCode(int code, String desc) {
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
}