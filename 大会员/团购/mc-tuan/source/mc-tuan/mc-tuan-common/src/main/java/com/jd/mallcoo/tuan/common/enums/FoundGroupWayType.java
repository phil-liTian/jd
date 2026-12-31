package com.jd.mallcoo.tuan.common.enums;

public enum FoundGroupWayType implements CommonEnum {
    None(0, "空"),
    SystemAuto(1, "系统自动成团"),
    ActiveJoin(2, "主动参与");

    private final int code;
    private final String desc;

    FoundGroupWayType(int code, String desc) {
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
