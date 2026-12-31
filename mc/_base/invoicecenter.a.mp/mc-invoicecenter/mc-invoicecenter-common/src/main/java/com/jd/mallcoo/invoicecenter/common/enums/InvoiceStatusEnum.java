package com.jd.mallcoo.invoicecenter.common.enums;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 14:34
 * @desc : 文件描述
 */
public enum InvoiceStatusEnum implements CommonEnum{

    /**
     * 预下单成功
     */
    PreOrderSuccess(1, "预下单成功"),

    /**
     * 预下单超时
     */
    PreOrderTimeout(-1, "预下单超时"),

    /**
     * 申请失败
     */
    InvoiceApplyFail(-4, "申请失败"),
    /**
     * 开票中
     */
    InvoiceOpening(2, "开票中"),
    /**
     * 开票超时
     */
    InvoiceTimeout(-2, "开票超时"),
    /**
     * 开票成功
     */
    InvoiceSuccess(3, "开票成功"),
    /**
     * 开票失败
     */
    InvoiceFail(-3, "开票失败");

    private final int code;
    private final String desc;

    InvoiceStatusEnum(int code, String desc) {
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
