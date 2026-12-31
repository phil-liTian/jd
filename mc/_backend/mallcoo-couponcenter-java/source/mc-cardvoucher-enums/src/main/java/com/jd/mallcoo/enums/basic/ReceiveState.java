package com.jd.mallcoo.enums.basic;

import com.jd.mallcoo.enums.CommonEnum;

/**
 * 领取状态
 */
public enum ReceiveState implements CommonEnum {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 已领取|1
     */
    Receive(1, "已领取"),

    /**
     * 未领取|2
     */
    NotReceive(2, "未领取");

    private final int code;
    private final String desc;

    ReceiveState(int code, String desc) {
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
