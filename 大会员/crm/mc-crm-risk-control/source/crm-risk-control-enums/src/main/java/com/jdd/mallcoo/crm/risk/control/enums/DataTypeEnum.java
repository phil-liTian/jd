package com.jdd.mallcoo.crm.risk.control.enums;

public enum DataTypeEnum implements CommonEnum {

    /**
     * 未设置
     */
    NONE(0, ""),
    /**
     * 项目
     */
    PROJECT(1, "项目"),
    /**
     * 业态
     */
    CATEGORY(2, "业态"),
    /**
     * 商户
     */
    SHOP(3, "商户"),
    /**
     * 积分动作
     */
    BONUSACTION(4,"积分动作"),
    ;

    /**
     * 枚举值
     */
    private final int code;
    private final String desc;

    DataTypeEnum(int code, String desc) {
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
