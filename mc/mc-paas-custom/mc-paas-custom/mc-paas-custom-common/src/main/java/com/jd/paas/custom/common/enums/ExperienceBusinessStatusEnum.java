package com.jd.paas.custom.common.enums;

/**
 * 体验业务状态枚举
 * 用于统一管理体验卡和活动的业务状态码
 */
public enum ExperienceBusinessStatusEnum implements CommonEnum {
    
    /** 您未开通会员卡 */
    NO_MEMBER_CARD(-1, "您未开通会员卡"),
    
    /** 当前有未到期的体验卡 */
    HAS_ACTIVE_CARD(-2, "当前有未到期的体验卡"),
    
    /** 体验活动不存在 */
    ACTIVITY_NOT_FOUND(-3, "体验活动不存在"),
    
    /** 活动已结束 */
    ACTIVITY_ENDED(-4, "活动已结束"),
    
    /** 活动尚未开始，敬请期待 */
    ACTIVITY_NOT_STARTED(-5, "活动尚未开始，敬请期待"),
    
    /** 本期体验卡已兑罄 */
    OUT_OF_STOCK(-6, "本期体验卡已兑罄"),
    
    /** 口令异常，请重新输入 */
    INVALID_PASSWORD(-7, "口令异常，请重新输入"),
    
    /** 口令尚未生效，请耐心等候 */
    PASSWORD_NOT_EFFECTIVE(-8, "口令尚未生效，请耐心等候"),
    
    /** 口令已过期 */
    PASSWORD_EXPIRED(-9, "口令已过期"),
    
    /** 当前等级已达体验卡等级 */
    LEVEL_TOO_HIGH(-10, "当前等级已达体验卡等级"),
    
    /** 此活动仅限业主参与 */
    OWNER_ONLY(-11, "此活动仅限业主参与"),

    /** 无导出兑换码可使用 */
    NO_REDEMPTION_CODE(-12, "无导出兑换码可使用"),

    /** 该兑换码已被使用 */
    REDEMPTION_CODE_USED(-13, "该兑换码已被使用"),

    /** 兑换码输入错误，请核对 */
    REDEMPTION_CODE_ERROR(-14, "兑换码输入错误，请核对"),

    /** 未领取 */
    NOT_CLAIMED(0, "未领取"),
    
    /** 成功 */
    SUCCESS(1, "成功"),

    /** 已兑换过（返回已有记录） */
    ALREADY_CLAIMED(2, "已兑换过");
    
    private final int code;
    private final String desc;
    
    ExperienceBusinessStatusEnum(int code, String desc) {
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