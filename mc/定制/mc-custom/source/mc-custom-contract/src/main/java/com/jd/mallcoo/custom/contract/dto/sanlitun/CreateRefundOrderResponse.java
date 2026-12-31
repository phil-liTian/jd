package com.jd.mallcoo.custom.contract.dto.sanlitun;

import lombok.Data;

import java.math.BigDecimal;
import java.time.LocalDate;
import java.time.LocalDateTime;

/**
 * 创建退款单返回值
 *
 * @author jiangzhiwei15
 */
public class CreateRefundOrderResponse {
    /**
     * 退款单ID
     */
    private String refundId;
    /**
     * 退款单号（业务系统）
     */
    private String refundNo;

    /**
     * 支付单ID
     */
    private String payOrderId;
    /**
     * 退款状态
     */
    private String refundState;
    /**
     * 支付单总金额
     */
    private BigDecimal payOrderAmount;
    /**
     * 退款金额
     */
    private BigDecimal refundAmount;
    /**
     * 退款申请时间
     */
    private String applyTime;

    /**
     * 退款时间
     */
    private String refundTime;
    /**
     * 失败原因
     */
    private String errMsg;

    public String getRefundId() {
        return refundId;
    }

    public void setRefundId(String refundId) {
        this.refundId = refundId;
    }

    public String getRefundNo() {
        return refundNo;
    }

    public void setRefundNo(String refundNo) {
        this.refundNo = refundNo;
    }

    public String getPayOrderId() {
        return payOrderId;
    }

    public void setPayOrderId(String payOrderId) {
        this.payOrderId = payOrderId;
    }

    public String getRefundState() {
        return refundState;
    }

    public void setRefundState(String refundState) {
        this.refundState = refundState;
    }

    public BigDecimal getPayOrderAmount() {
        return payOrderAmount;
    }

    public void setPayOrderAmount(BigDecimal payOrderAmount) {
        this.payOrderAmount = payOrderAmount;
    }

    public BigDecimal getRefundAmount() {
        return refundAmount;
    }

    public void setRefundAmount(BigDecimal refundAmount) {
        this.refundAmount = refundAmount;
    }

    public String getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(String applyTime) {
        this.applyTime = applyTime;
    }

    public String getRefundTime() {
        return refundTime;
    }

    public void setRefundTime(String refundTime) {
        this.refundTime = refundTime;
    }

    public String getErrMsg() {
        return errMsg;
    }

    public void setErrMsg(String errMsg) {
        this.errMsg = errMsg;
    }
}
