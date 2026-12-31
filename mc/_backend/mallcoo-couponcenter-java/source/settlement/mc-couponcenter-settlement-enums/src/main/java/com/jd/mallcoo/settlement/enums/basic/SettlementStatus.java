package com.jd.mallcoo.settlement.enums.basic;

import com.jd.mallcoo.enums.CommonEnum;

/**
 * 结算状态
 */
public enum SettlementStatus implements CommonEnum {
    /**
     * 无意义，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义，防止某些序列化工具在序列化时报错"),

    /**
     * 核销
     */
    Use(1, "核销"),

    /**
     * 撤销核销
     */
    CancelUse(2, "撤销核销");

    private final int code;
    private final String desc;

    SettlementStatus(int code, String desc) {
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
