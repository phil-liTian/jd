package com.jd.mallcoo.sms.center.common.enums.sendRecord;

import com.jd.mallcoo.sms.center.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2024-07-25
 * 发送短信的状态
 */
public enum SendStatusEnum implements CommonEnum {
    /**
     * 未处理
     */
    NONE(0,"未处理"),
    /**
     * 发送中
     */
    UN_CONFIRMED(1,"未确认"),
    /**
     * 发送成功
     */
    SEND_SUCCESS(2,"发送成功"),
    /**
     * 发送失败
     */
    SEND_FAIL(3,"发送失败");

    private final int code;
    private final String desc;

    SendStatusEnum(int code, String desc) {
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

