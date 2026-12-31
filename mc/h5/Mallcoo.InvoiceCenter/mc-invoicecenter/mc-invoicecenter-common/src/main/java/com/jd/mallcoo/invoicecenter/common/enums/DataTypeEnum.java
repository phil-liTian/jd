package com.jd.mallcoo.invoicecenter.common.enums;

/**
 * @author : penghaiqing3
 * @date : 2023/10/16 17:00
 * @desc : 基础数据类型
 */
public enum DataTypeEnum implements CommonEnum {
    /**
     * 开票业务
     */
    InvoiceBusiness(1, "开票业务"),

    /**
     * 开票平台
     */
    PlateForm(2, "开票平台");

    private final int code;
    private final String desc;

    DataTypeEnum(int code, String desc) {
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
