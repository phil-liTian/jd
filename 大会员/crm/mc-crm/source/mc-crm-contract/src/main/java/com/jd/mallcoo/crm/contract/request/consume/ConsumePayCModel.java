package com.jd.mallcoo.crm.contract.request.consume;

import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;

public class ConsumePayCModel {
    /// <summary>
    /// 支付方式
    /// </summary>
    @ApiModelProperty(value = "支付方式")
    private Integer PayType;
    /// <summary>
    ///支付金额
    /// </summary>
    @ApiModelProperty(value = "支付金额")
    private BigDecimal Amount;
    /// <summary>
    /// 支付单号
    /// </summary>
    @ApiModelProperty(value = "支付单号")
    private String PayNo;

    public Integer getPayType() {
        return PayType;
    }

    public void setPayType(Integer payType) {
        PayType = payType;
    }

    public BigDecimal getAmount() {
        return Amount;
    }

    public void setAmount(BigDecimal amount) {
        Amount = amount;
    }

    public String getPayNo() {
        return PayNo;
    }

    public void setPayNo(String payNo) {
        PayNo = payNo;
    }
}
