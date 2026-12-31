package com.jd.paas.custom.common.enums;

/**
 * @Author Liu-Peng
 * @Date 2026/7/28
 * @Desc 企业签约状态
 */
public enum EnterpriseSignStatusEnum implements CommonEnum {
    /**
     * 合作中
     */
    COOPERATING(1, "合作中"),
    /**
     * 待签约
     */
    PENDING(2, "待签约"),
    /**
     * 已终止
     */
    TERMINATED(3, "已终止");

    private final int code;
    private final String desc;

    EnterpriseSignStatusEnum(int code, String desc) {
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
