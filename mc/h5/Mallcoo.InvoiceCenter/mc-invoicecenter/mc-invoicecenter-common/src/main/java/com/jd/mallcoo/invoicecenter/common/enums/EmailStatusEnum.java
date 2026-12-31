package com.jd.mallcoo.invoicecenter.common.enums;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 14:37
 * @desc : 文件描述
 */
public enum EmailStatusEnum implements CommonEnum{

    /**
     * 未知
     */
    UnKnow(-1, "--"),

    /**
     * 未填写
     */
    NotInput(0, "未填写"),

    /**
     * 待发送
     */
    ToBeSent(1, "待发送"),

    /**
     * 已发送
     */
    BeenSent(2, "已发送"),

    /**
     * 发送中
     */
    Sending(3, "发送中"),

    /**
     * 发送失败
     */
    SendFail(-2, "发送失败");

    private final int code;
    private final String desc;

    EmailStatusEnum(int code, String desc) {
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
