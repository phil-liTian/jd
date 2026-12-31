package com.jd.paas.custom.common.enums;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4 16:38
 * @Desc 券核销规则状态
 */
public enum CouponVerificationRuleEnum implements CommonEnum {
    /**
     * 待生效
     */
    PENDING(0,"待生效"),
    /**
     * 生效中
     */
    ACTIVE(1,"生效中"),
    /**
     * 已下架
     */
    INACTIVE(2,"已下架");

    private final int code;
    private final String desc;

    CouponVerificationRuleEnum(int code, String desc) {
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
