package com.jd.mallcoo.crm.enums;

public enum TaskStatusEnum {

    /**
     * 就绪
     */
    READY(0, "就绪"),
    /**
     * 运行中
     */
    RUNNING(1, "运行中"),
    /**
     * 成功
     */
    Success(2, "成功"),
    /**
     * 失败
     */
    FAIL(3, "失败");


    TaskStatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    private int code;
    private String desc;

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }
}
