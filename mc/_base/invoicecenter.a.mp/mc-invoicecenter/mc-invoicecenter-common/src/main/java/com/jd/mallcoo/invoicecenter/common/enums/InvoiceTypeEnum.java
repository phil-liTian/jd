package com.jd.mallcoo.invoicecenter.common.enums;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 14:25
 * @desc : 文件描述
 */
public enum InvoiceTypeEnum implements CommonEnum{

    /**
     * 未知
     */
    UnKnow(0, "--"),

    /**
     * 企业
     */
    Enterprise(1, "企业"),

    /**
     * 个人
     */
    Personal(2, "个人");

    private final int code;
    private final String desc;

    InvoiceTypeEnum(int code, String desc) {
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
