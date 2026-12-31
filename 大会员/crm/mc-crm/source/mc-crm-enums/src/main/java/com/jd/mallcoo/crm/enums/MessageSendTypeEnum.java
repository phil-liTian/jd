package com.jd.mallcoo.crm.enums;

/**
 * 消息发送类型枚举
 *
 * @author yuanchengman
 * @date 2021-07-23
 */
public enum MessageSendTypeEnum implements CommonEnum {
    /**
     * 接口
     */
    API(1, "接口"),
    /**
     * 消息队列
     */
    MQ(2, "消息队列");


    MessageSendTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    private int code;
    private String desc;

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
