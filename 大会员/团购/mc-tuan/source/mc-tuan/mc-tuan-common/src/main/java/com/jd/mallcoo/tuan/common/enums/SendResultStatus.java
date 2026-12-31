package com.jd.mallcoo.tuan.common.enums;

/**
 * 发放结果
 */
public enum SendResultStatus implements CommonEnum {
    None(0, ""),
    Success(1, "成功"),
    Failure(2, "失败"),
    Sending(3, "发放中");


    private final int code;
    private final String desc;

    SendResultStatus(int code, String desc) {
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
