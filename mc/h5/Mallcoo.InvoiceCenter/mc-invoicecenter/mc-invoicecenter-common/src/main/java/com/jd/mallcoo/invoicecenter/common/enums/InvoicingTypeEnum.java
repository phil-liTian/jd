package com.jd.mallcoo.invoicecenter.common.enums;

/**
 * @author : penghaiqing3
 * @date : 2023/7/26 15:34
 * @desc : 文件描述
 */
public enum InvoicingTypeEnum implements  CommonEnum{

    /**
     * 电子普票
     */
    VATEI(1, "电子普票"),

    /**
     * 增值税电子专用发票
     */
    VATESI(2, "增值税电子专用发票");

    private final int code;
    private final String desc;

    InvoicingTypeEnum(int code, String desc) {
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
