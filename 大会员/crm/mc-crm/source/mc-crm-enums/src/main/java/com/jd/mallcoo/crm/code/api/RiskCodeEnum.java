package com.jd.mallcoo.crm.code.api;

/**
 * @author zhongjianxian
 * @date 2021-01-05
 */
public enum RiskCodeEnum {
    /**
     * 风控拦截
     */
    RISK_ERROR(3001,"风控拦截"),
    /**
     * 风控待审核
     */
    RISK_REVIEW(3002,"风控待审核");
//    /**
//     * 黑名单用户不允许开卡
//     */
//    RISK_USER_NOT_REGISTER(3001, "黑名单用户不允许开卡"),
//    /**
//     * 黑名单用户不允许消费
//     */
//    RISK_USER_NOT_CONSUME(3002, "黑名单用户不允许消费"),
//    /**
//     * 黑名单用户不允许增加积分
//     */
//    RISK_USER_NOT_ADD_BONUS(3003, "黑名单用户不允许增加积分"),
//    /**
//     * 黑名单用户不允许使用积分
//     */
//    RISK_USER_NOT_USE_BONUS(3004, "黑名单用户不允许使用积分"),
//    /**
//     * 风控驳回
//     */
//    RISK_REJECT(3005, "风控驳回"),
//    /**
//     * 风控待审核列表
//     */
//    RISK_WAIT_VERIFY_LIST(3006, "风控待审核列表");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    RiskCodeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static RiskCodeEnum getEnum(int code) {
        for (RiskCodeEnum e : RiskCodeEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}


