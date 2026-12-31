package com.jd.mallcoo.custom.core.client.paycenter.dto;

import lombok.Data;

import java.math.BigDecimal;

/**
 * @author jiangzhiwei15
 */
public class CombineCreateRefundRequest {
    /**
     * 退款单号
     */
    private String refundNo;
    /**
     * 支付单号
     */
    private String orderNo;
    /**
     * 退款金额
     */
    private BigDecimal amount;
    /**
     * 操作员用户ID
     */
    private Long operatorUserId;
    /**
     * 操作员名字
     */
    private String operatorName ;
    /**
     * 退款原因
     */
    private String refundDes;
    /**
     * 发起退款的应用ID
     */
    private Integer appId;

    public String getRefundNo() {
        return refundNo;
    }

    public void setRefundNo(String refundNo) {
        this.refundNo = refundNo;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public Long getOperatorUserId() {
        return operatorUserId;
    }

    public void setOperatorUserId(Long operatorUserId) {
        this.operatorUserId = operatorUserId;
    }

    public String getOperatorName() {
        return operatorName;
    }

    public void setOperatorName(String operatorName) {
        this.operatorName = operatorName;
    }

    public String getRefundDes() {
        return refundDes;
    }

    public void setRefundDes(String refundDes) {
        this.refundDes = refundDes;
    }

    public Integer getAppId() {
        return appId;
    }

    public void setAppId(Integer appId) {
        this.appId = appId;
    }
}
