package com.jd.mallcoo.crm.mp.export;

import com.jd.mallcoo.crm.enums.PayTypeEnum;

import java.math.BigDecimal;

public class ConsumePayExport {
    /**
     * 支付单号
     */
    private String payNo;
    /**
     * 支付金额
     */
    private BigDecimal amount;
    /**
     * 支付方式
     */
    private Integer payType;

    /**
     * 支付方式_文本
     */
    private String payTypeDesc;

    public ConsumePayExport(String payNo, BigDecimal amount, Integer payType) {
        this.payNo = payNo;
        this.amount = amount;
        this.payType = payType;
    }

    public String getPayNo() {
        return payNo;
    }

    public void setPayNo(String payNo) {
        this.payNo = payNo;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public Integer getPayType() {
        return payType;
    }

    public void setPayType(Integer payType) {
        this.payType = payType;
    }

    public String getPayTypeDesc() {
        return PayTypeEnum.getEnum(this.payType).getDesc();
    }
}
