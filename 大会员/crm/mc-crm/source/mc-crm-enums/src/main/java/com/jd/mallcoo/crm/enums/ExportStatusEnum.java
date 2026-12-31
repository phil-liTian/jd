package com.jd.mallcoo.crm.enums;

public enum ExportStatusEnum {
    /**
     * 待生成
     */
    WAIT(0,"待生成"),
    /**
     * 生成中
     */
    RUNNING(1,"生成中"),

    /**
     * 已生成
     */
    FINISHED(2,"已生成"),
    /**
     * 生成失败
     */
    ERROR(3,"生成失败");


    ExportStatusEnum(int code, String desc) {
        this.code = code;
        this.desc=desc;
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
