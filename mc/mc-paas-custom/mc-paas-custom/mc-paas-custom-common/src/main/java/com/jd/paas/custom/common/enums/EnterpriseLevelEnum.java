package com.jd.paas.custom.common.enums;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业等级
 */
public enum EnterpriseLevelEnum implements CommonEnum {
    /**
     * 注册企业会员
     */
    REGISTER(1, "注册企业会员"),
    /**
     * 高级企业会员
     */
    SENIOR(2, "高级企业会员");

    private final int code;
    private final String desc;

    EnterpriseLevelEnum(int code, String desc) {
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
