package com.jd.mallcoo.crm.enums;

/**
 * 客服台可跳转业务操作
 *
 * @author wangchongfei
 * @date 2024/04/22 20:05
 */
public enum MSDCanJumpActionEnum {
    /**
     * 未设置
     */
    NONE(0, ""),

    Consume(1, "录入消费积分"),

    ;

    private final int code;
    private final String desc;

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }

    MSDCanJumpActionEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
}
