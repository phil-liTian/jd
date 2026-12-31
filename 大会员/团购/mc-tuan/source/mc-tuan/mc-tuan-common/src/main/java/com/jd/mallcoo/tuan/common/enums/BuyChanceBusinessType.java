package com.jd.mallcoo.tuan.common.enums;

/**
 * 团购机会业务类型
 */
public enum BuyChanceBusinessType implements CommonEnum {
    None(0, "空"),
    IMS(1, "IMS"),
    JDFree(2, "京东白得"),
    Medal(3, "勋章"),
    OpenPlatform(4, "开放平台"),
    Invite(5, "邀请有礼"),
    Other(50, "其他");

    private final int code;
    private final String desc;

    BuyChanceBusinessType(int code, String desc) {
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
