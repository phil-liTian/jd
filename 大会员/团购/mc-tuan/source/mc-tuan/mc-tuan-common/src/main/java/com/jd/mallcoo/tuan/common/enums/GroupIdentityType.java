package com.jd.mallcoo.tuan.common.enums;

public enum GroupIdentityType implements CommonEnum {
    Leader(0, "团长"),
    Member(1, "团员");

    private final int code;
    private final String desc;

    GroupIdentityType(int code, String desc) {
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
