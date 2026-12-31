package com.jd.mallcoo.cardvoucher.enums.Client;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 接口客户端代码
 */
public enum Code implements CommonEnum {
    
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
    ParameterError(3, "参数错误"),
    
    /**
     * 暂无数据
     */
    DataIsNull(6, "暂无数据"),
    
    // endregion
    
    // region 券异常（601 - 800）
    
    /**
     * 服务器异常，请稍后再试
     */
    ServiceError(601, "服务器操作异常，请稍后再试"),
    
    /**
     * 没有登录
     */
    NotLogin(602, "您尚未登录，请先登录后再进行操作"),
    
    /**
     * 请求过于频繁
     */
    TooFrequentRequest(603, "请求过于频繁，您在%s秒内无法再次操作，请稍后再试！"),
    
    /**
     * 数据已经存在
     */
    DataAlreadyExists(604, "您输入的数据已经存在，请仔细检查"),
    
    /**
     * 商务服务名称不能为空
     */
    BusineServiceNameNotEmpty(605, "商务服务名称不能为空"),
    
    /**
     * 券名称不能为空
     */
    VoucherNameNotEmpty(606, "券名称不能为空"),
    
    /**
     * 副标题不能为空
     */
    SubtitleNotEmpty(607, "副标题不能为空"),
    
    /**
     * 卡券颜色不能为空
     */
    VoucherColorNotEmpty(608, "卡券颜色不能为空"),
    
    /**
     * 减免金额不能为空
     */
    ReduceMoneyNotEmpty(609, "减免金额不能为空"),
    
    /**
     * 修改条件不能为空
     */
    ModifyConditionNotEmpty(610, "修改条件不能为空"),
    
    /**
     * 操作提示不能为空
     */
    OperationTipsNotEmpty(611, "操作提示不能为空"),
    
    /**
     * 使用须知不能为空
     */
    UseDescNotEmpty(612, "使用须知不能为空"),
    
    /**
     * 数据不存在
     */
    DataEmpty(613, "数据不存在"),
    
    /**
     * 上传的文件没有数据
     */
    FileNotEmpty(614, "上传的文件没有数据"),
    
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
     * 数据异常，请联系开发人员
     */
    DataError(618, "数据异常，请联系开发人员"),
    
    /**
     * 数据导入成功，库存修改失败
     */
    ImportSuccessStoreCountUpdateFailure(619, "数据导入成功，库存修改失败"),
    
    /**
     * 折扣额度必须在1 - 9.9之间
     */
    DiscountAmountError(620, "折扣额度必须在1 - 9.9之间"),
    
    /**
     * 请选择优惠内容，并输入相关优惠信息
     */
    PreferentialNotEmpty(621, "请选择优惠内容，并输入相关优惠信息"),
    
    /**
     * 核销成功，核销统计失败
     */
    VerifySuccessStatisticsError(622, "核销成功，核销统计失败"),
    
    /**
     * 商场ID不能为空
     */
    MallIDNotEmpty(623, "商场ID不能为空"),
    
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
     * 手机号码不能为空
     */
    MobileNotEmpty(627, "手机号码不能为空"),
    
    /**
     * 当前数据的数量小于需要被删除的数量
     */
    DataIsLessThanTheNumberOfDeleted(628, "当前数据的数量小于需要被删除的数量"),
    
    /**
     * 库存恢复失败
     */
    RestoreFailed(629, "库存恢复失败"),
    
    /**
     * 开始时间不能晚于之前设定的时间，且结束时间不能早于之前设定的时间
     */
    BuNengXiaoYuShangCiXuanZeDeShiJianFanWei(630, "开始时间不能晚于之前设定的时间，且结束时间不能早于之前设定的时间"),
    
    /**
     * 猫酷系统创建成功，创建微信卡券失败
     */
    CreateWXCardFailed(631, "猫酷系统创建成功，创建微信卡券失败"),
    
    /**
     * 猫酷系统更新成功，更新微信卡券失败
     */
    WXCardUpdateFailed(632, "猫酷系统更新成功，更新微信卡券失败"),
    
    /**
     * 核销口令错误
     */
    VerifyPasswordError(633, "核销口令错误"),
    
    /**
     * 未启用口令核销功能
     */
    VerifyPasswordDisable(634, "未启用口令核销功能"),
    
    /**
     * 尚未开通此类券的口令核销功能
     */
    VerifyPasswordNotSupported(635, "尚未开通此类券的口令核销功能"),
    
    /**
     * 当日领取库存不足
     */
    EDGetInventoryShortage(636, "当日领取库存不足"),
    
    /**
     * 用户领取库存不足
     */
    UserGetInventoryShortage(637, "用户领取库存不足"),
    
    /**
     * 已经领取过
     */
    CouponReceive(638, "已经领取过"),
    
    /**
     * 抵消停车时长必须是大于0的整数
     */
    InsteadTimeIsNotInt(639, "抵消停车时长必须是大于0的整数"),
    
    /**
     * 抵消停车费必须为两位有效数字
     */
    InsteadMoneyOnly2DecimalDigits(640, "抵消停车费必须为两位有效数字"),
    
    /**
     * 核销商户错误
     */
    VerificationShopError(641, "核销商户错误"),
    
    /**
     * 当前券已经被删除
     */
    CouponDelete(642, "当前券已经被删除"),
    
    /**
     * 开始日期不能小于当前时间
     */
    BeginBuNengXiaoYuNow(643, "开始日期不能小于当前时间"),
    
    /**
     * 编辑固定日期的结束日期不能小于当前时间
     */
    EndBuNengXiaoYuNow(644, "编辑固定日期的结束日期不能小于当前时间"),
    
    /**
     * 获取微信公众号临时二维码失败，请重试
     */
    GetWXQrCodeFailure(645, "获取微信公众号临时二维码失败，请重试"),
    
    /**
     * 请选择核销类型
     */
    VerificationTypeCheckFail(646, "请选择核销类型"),
    
    /**
     * 投放失败，此券类型已经被投放过
     */
    PutInError(647, "投放失败，此券类型已经被投放过"),
    
    /**
     * 没有发券的权限
     */
    NotSendCouponPower(648, "没有发券的权限"),
    
    /**
     * 含有非正常或非冻结状态的券
     */
    HasExecpCoupon(649, "含有非正常或非冻结状态的券"),
    
    /**
     * 含有不可退的券
     */
    NotCancelCoupon(650, "含有不可退的券"),
    
    /**
     * 团购撤销状态修改失败
     */
    CouponCancelError(651, "团购撤销状态修改失败"),
    
    /**
     * 团购撤销库存还原失败
     */
    CouponStockCancelError(652, "团购撤销库存还原失败"),
    
    /**
     * 团购撤销数量还原失败
     */
    CouponCancelCountError(653, "团购撤销数量还原失败"),
    
    /**
     * 追踪ID不能为空
     */
    TraceIDNotEmpty(654, "追踪ID不能为空"),
    
    /**
     * 标题不能为空
     */
    TitleNotEmpty(656, "标题不能为空,请先输入标题"),
    
    /**
     * 请选择至少一张券进行投放
     */
    PutInCouponNotEmpty(657, "请选择至少一张券进行投放"),
    
    /**
     * 库存不能为空
     */
    StockNotEmpty(658, "库存不能为空"),
    
    /**
     * 数据太多
     */
    DataOverflow(659, "数据太多"),
    
    /**
     * 数据模板错误
     */
    FileTemplateError(660, "数据模板错误"),
    
    /**
     * 商户编号错误
     */
    ShopCodeError(661, "商户编号错误"),
    
    /**
     * 核销商户不能为空，此券为商户券如果需要核销则必须传入ShopID或ShopCode
     */
    VerificationShopNotEmpty(662, "核销商户不能为空，此券为商户券如果需要核销则必须传入ShopID或ShopCode"),
    
    /**
     * 小票二维码已被使用
     */
    STQRCodeUse(663, "小票二维码已被使用"),
    
    /**
     * 券码错误
     */
    VCodeError(664, "券码错误"),
    
    /**
     * 券状态异常无法核销
     */
    NotVerification(665, "券状态异常无法核销"),
    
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
     * 更新券每日领取库存失败
     */
    UpdateEDGetFailure(670, "更新券每日领取库存失败"),
    
    /**
     * 更新券每人领取库存失败
     */
    UpdateEPGetFailure(671, "更新券每人领取库存失败"),
    
    /**
     * 用户ID错误
     */
    UserIDError(672, "更新券每人领取库存失败"),
    
    /**
     * 投放ID错误
     */
    PICMIDError(673, "投放ID错误"),
    
    /**
     * 券已投放，不能再对券模板进行修改
     */
    UpdateCommonFiledFailure(674, "券已投放，不能再对券模板进行修改"),
    
    /**
     * 券已投放，不能再对券模板进行删除
     */
    DeleteCommonFiledFailure(675, "券已投放，不能再对券模板进行删除"),
    
    /**
     * 上传的文件格式有误
     */
    FileNotSpecifiedFormat(676, "上传的文件格式有误"),
    
    // endregion
    
    // region 积分服务异常编码（2000-2050）
    
    /**
     * 积分超过上限
     */
    AboveLimit(2003, "积分超过上限"),
    
    // endregion
    
    // region 开放平台异常编码（切记不可随意新增）
    
    /**
     * 用户不存在或者已经冻结
     */
    UserIsNull(30017, "用户不存在或者已经冻结");
    
    // endregion
    
    private final int code;
    private final String desc;
    
    Code(int code, String desc) {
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
