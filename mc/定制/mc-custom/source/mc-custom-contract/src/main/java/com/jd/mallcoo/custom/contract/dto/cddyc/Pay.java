package com.jd.mallcoo.custom.contract.dto.cddyc;

public class Pay {
//    /**
//     * 支付银行编号
//     */
//    private String cardBank;
//    /**
//     * 银行卡号
//     */
//    private String cardNumber;
    /**
     * 优惠金额
     */
    private Double discountAmt;
    /**
     * 实收金额
     */
    private Double payAmt;
    /**
     * 支付方式
     */
    private String paymentMethod;
    /**
     * 支付时间(yyyyMMddhhmmss)
     */
    private String time;
    /**
     * 支付金额(应收金额)
     */
    private Double value;

    public Double getDiscountAmt() {
        return discountAmt;
    }

    public void setDiscountAmt(Double discountAmt) {
        this.discountAmt = discountAmt;
    }

    public Double getPayAmt() {
        return payAmt;
    }

    public void setPayAmt(Double payAmt) {
        this.payAmt = payAmt;
    }

    public String getPaymentMethod() {
        return paymentMethod;
    }

    public void setPaymentMethod(String paymentMethod) {
        this.paymentMethod = paymentMethod;
    }

    public String getTime() {
        return time;
    }

    public void setTime(String time) {
        this.time = time;
    }

    public Double getValue() {
        return value;
    }

    public void setValue(Double value) {
        this.value = value;
    }
}
