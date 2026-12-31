package com.jd.mallcoo.crm.enums;

/**
 * @author zhongjianxian
 * @date 2021-01-06
 */
public enum RiskBonusHandleTypeEnum {

    /**
     * 未知
     */
    NONE(0,"未知"),
    /**
     * 积零分
     */
    ZERO(1,"积零分"),
    /**
     * 驳回
     */
    REJECT(2,"驳回"),
    /**
     * 进入待审核列表
     */
    TO_AUDIT(3,"进入待审核列表"),
    /**
     * 通过并生成审核记录
     */
    AUDITED(4,"通过并生成审核记录"),
    /**
     * 黑名单进入待审核列表
     */
    BLACK_AUDITED(5, "黑名单进入待审核列表");

    /**
     * 枚举值
     */
    private final int code;

    private final String message;

    private static final RiskBonusHandleTypeEnum[] VALUES = RiskBonusHandleTypeEnum.values();

    RiskBonusHandleTypeEnum(int code, String message) {
        this.code = code;
        this.message = message;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return message;
    }

    public static RiskBonusHandleTypeEnum getEnum(int code) {
        for (RiskBonusHandleTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
