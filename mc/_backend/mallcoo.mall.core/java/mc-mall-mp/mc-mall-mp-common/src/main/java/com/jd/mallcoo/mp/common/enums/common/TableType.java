package com.jd.mallcoo.mp.common.enums.common;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 表类型
 *
 * @author mallcoo
 */
public enum TableType implements CommonEnum {
    /**
     * 商场表
     */
    MALL(1, "商场表"),
    /**
     * 商户表
     */
    SHOP(2, "商户表"),
    /**
     * 用户表
     */
    USER(3, "用户表");

    private final int code;
    private final String desc;

    TableType(int code, String desc) {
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
