package com.jd.mallcoo.invoicecenter.common.enums;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 14:46
 * @desc : 文件描述
 */
public enum SMSStatusEnum implements CommonEnum{
    /**
     * 无意义
     */
    UnKnow(-3, "无意义"),
    /**
     * 发送失败
     */
    SendFail(-2, "发送失败"),
    /**
     * 未填写
     */
    NotInput(-1, "未填写"),
    /**
     * 未授权
     */
    UnAuth(0, "未授权"),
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
    Sending(3, "发送中");

    private final int code;
    private final String desc;

    SMSStatusEnum(int code, String desc) {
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
