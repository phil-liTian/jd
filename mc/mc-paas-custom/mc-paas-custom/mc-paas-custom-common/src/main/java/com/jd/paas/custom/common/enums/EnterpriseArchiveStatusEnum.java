package com.jd.paas.custom.common.enums;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业档案状态
 */
public enum EnterpriseArchiveStatusEnum implements CommonEnum {
    /**
     * 有效
     */
    ACTIVE(1, "有效"),
    /**
     * 失效
     */
    INACTIVE(2, "失效");

    private final int code;
    private final String desc;

    EnterpriseArchiveStatusEnum(int code, String desc) {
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
