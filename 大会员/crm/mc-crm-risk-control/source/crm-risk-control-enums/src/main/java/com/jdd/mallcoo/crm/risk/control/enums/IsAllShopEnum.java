package com.jdd.mallcoo.crm.risk.control.enums;

/**
 * 是否是全部商户
 *
 * @author yuanchengman
 * @date 2020-12-16
 */
public enum IsAllShopEnum implements CommonEnum {

    NONE(0, "未设置"),
    NO(1, "否"),
    YES(2, "是");

    private final int code;
    private final String desc;

    IsAllShopEnum(int code, String desc) {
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
