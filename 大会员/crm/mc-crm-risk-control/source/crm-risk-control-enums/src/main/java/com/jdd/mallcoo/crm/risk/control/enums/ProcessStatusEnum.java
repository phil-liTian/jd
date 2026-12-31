package com.jdd.mallcoo.crm.risk.control.enums;

/**
 * 处理状态
 *
 * @author yuanchengman
 * @date 2020-12-08
 */
public enum ProcessStatusEnum implements CommonEnum {

    NONE(0, ""),
    UN_PROCESS(1, "待处理"),
    PROCESSED(2, "已处理");

    private final int code;
    private final String desc;

    ProcessStatusEnum(int code, String desc) {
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
