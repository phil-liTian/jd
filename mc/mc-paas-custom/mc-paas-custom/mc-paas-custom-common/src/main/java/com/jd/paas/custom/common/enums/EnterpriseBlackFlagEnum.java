package com.jd.paas.custom.common.enums;

/**
 * @Author Liu-Peng
 * @Date 2026/8/28
 * @Desc 企业黑名单标识
 */
public enum EnterpriseBlackFlagEnum implements CommonEnum {
    /**
     * 非黑名单
     */
    NOT_BLACK(0, "否"),
    /**
     * 黑名单
     */
    BLACK(1, "是");

    private final int code;
    private final String desc;

    EnterpriseBlackFlagEnum(int code, String desc) {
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
