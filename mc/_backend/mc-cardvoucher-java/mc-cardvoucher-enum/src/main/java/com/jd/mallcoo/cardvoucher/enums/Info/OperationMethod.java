package com.jd.mallcoo.cardvoucher.enums.Info;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 券操作方
 */
public enum OperationMethod implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 商场
     */
    Mall(2, "商场"),

    /**
     * 商户
     */
    Shop(3, "商户");

    private final int code;
    private final String desc;

    OperationMethod(int code, String desc) {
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
