package com.jd.mallcoo.sms.center.common.enums.sendRecord;

import com.jd.mallcoo.sms.center.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2024-07-25
 * 调用第三方接口状态
 */
public enum InvokeAPIStatusEnum implements CommonEnum {
    /**
     * 未处理
     */
    NONE(0,"未处理"),
    /**
     * 发送成功
     */
    SUCCESS(1,"发送成功"),
    /**
     * 发送失败
     */
    FAIL(2,"发送失败");

    private final int code;
    private final String desc;

    InvokeAPIStatusEnum(int code, String desc) {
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
