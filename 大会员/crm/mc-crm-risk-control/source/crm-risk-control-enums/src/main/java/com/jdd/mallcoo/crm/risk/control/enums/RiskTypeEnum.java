package com.jdd.mallcoo.crm.risk.control.enums;

/**
 * 风险标记类型
 *
 * @author YUANCHENGMAN
 * @date 2020-12-02
 */
public enum RiskTypeEnum implements CommonEnum {
    /**
     * 未设置
     */
    NONE(0, "未设置"),
    /**
     * 异常用户风控
     */
    RISK_CONTROL(1, "异常用户风控"),
    /**
     * IMS系统判定
     */
    IMS(2, "IMS系统判定"),
    /**
     * 其他
     */
    OTHER(3, "其他");

    private final int code;
    private final String desc;

    RiskTypeEnum(int code, String desc) {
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
