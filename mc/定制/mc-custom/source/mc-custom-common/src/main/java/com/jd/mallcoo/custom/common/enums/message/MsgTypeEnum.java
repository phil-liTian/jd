package com.jd.mallcoo.custom.common.enums.message;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 14:21
 * @desc : 消息类型
 */
public enum MsgTypeEnum implements CommonEnum {
    /**
     * 文本消息
     */
    Text(1, "文本消息"),

    /**
     * 卡片消息
     */
    Card(2, "卡片消息");

    private final int code;
    private final String desc;

    MsgTypeEnum(int code, String desc) {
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