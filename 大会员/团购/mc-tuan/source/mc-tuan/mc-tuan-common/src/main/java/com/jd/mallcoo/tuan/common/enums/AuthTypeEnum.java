package com.jd.mallcoo.tuan.common.enums;

public enum AuthTypeEnum {
    APP(1, "C端认证"),
    MP(2, "MP后台认证"),
    SECRET(3, "SECRET方式认证");

    private final int code;
    private final String desc;

    private AuthTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }
}
