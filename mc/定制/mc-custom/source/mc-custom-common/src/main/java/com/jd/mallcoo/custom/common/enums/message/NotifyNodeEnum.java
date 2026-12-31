package com.jd.mallcoo.custom.common.enums.message;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 14:14
 * @desc : 通知节点
 */
public enum NotifyNodeEnum implements CommonEnum {
    /**
     * 重要客户到店消费提醒
     */
    VIPVisit(1, "重要客户到店消费提醒");

    private final int code;
    private final String desc;

    NotifyNodeEnum(int code, String desc) {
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