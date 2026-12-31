package com.jd.paas.custom.common.enums;

/**
 * @Author penghaiqing3
 * @Date 2025/2/8 17:45
 * @Desc TODO
 */
public enum CompensateStatusEnum implements CommonEnum {
    /**
     * 待确认
     */
    WAIT_CONFIRM(1,"待确认"),
    /**
     * 成功
     */
    SUCCESS(2,"成功"),
    /**
     * 已撤销
     */
    CANCEL(3,"已撤销");

    private final int code;
    private final String desc;

    CompensateStatusEnum(int code, String desc) {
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
