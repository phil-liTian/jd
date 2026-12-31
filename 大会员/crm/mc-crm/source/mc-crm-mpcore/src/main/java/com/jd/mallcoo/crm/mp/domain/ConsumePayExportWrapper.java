package com.jd.mallcoo.crm.mp.domain;

import java.math.BigDecimal;

public class ConsumePayExportWrapper {
    /**
     * 交易id
     */
    private String tradeId;
    /**
     * 项目id
     */
    private Long projectId;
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

    public String getTradeId() {
        return tradeId;
    }

    public void setTradeId(String tradeId) {
        this.tradeId = tradeId;
    }

    public Long getProjectId() {
        return projectId;
    }

    public void setProjectId(Long projectId) {
        this.projectId = projectId;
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
}
