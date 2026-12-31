package com.jd.mallcoo.custom.common.enums.message;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 14:39
 * @desc : 发送结果
 */
public enum SendResultEnum implements CommonEnum {
    /**
     * 未获得发送结果
     */
    UnKnow(0, "未获得发送结果"),

    Sending(1, "发送中"),

    SendSuccess(2, "发送成功"),

    sendFail(-2, "发送失败");

    private final int code;
    private final String desc;

    SendResultEnum(int code, String desc) {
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