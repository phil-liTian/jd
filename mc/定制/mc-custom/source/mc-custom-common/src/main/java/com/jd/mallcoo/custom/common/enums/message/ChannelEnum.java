package com.jd.mallcoo.custom.common.enums.message;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 14:18
 * @desc : 通知渠道
 */
public enum ChannelEnum implements CommonEnum {
    /**
     * 企业微信
     */
    WeCom(1, "企业微信");

    private final int code;
    private final String desc;

    ChannelEnum(int code, String desc) {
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
