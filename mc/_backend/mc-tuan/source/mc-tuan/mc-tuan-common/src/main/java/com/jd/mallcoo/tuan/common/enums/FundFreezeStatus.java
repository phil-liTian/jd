package com.jd.mallcoo.tuan.common.enums;

/**
 * 冻结状态
 */
public enum FundFreezeStatus implements CommonEnum {
    None(0, ""),
    Wait(1, "未解冻"),
    UnFreezing(2, "解冻中"),
    UnFreezed(3, "已解冻");

    private final int code;
    private final String desc;

    FundFreezeStatus(int code, String desc) {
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
