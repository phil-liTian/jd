package com.jd.mallcoo.crm.enums;

public enum UpDeTaskTypeEnum {
    /**
     * 未设置
     */
    NONE(0),
    /**
     * 正常升降级|1
     */
    NORMAL(1),
    /**
     * 退货退积分重算|2
     */
    RECALCULATE(2);


    private int code;

    UpDeTaskTypeEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return this.code;
    }
}