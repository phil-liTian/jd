package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2024/3/29 14:25
 * @desc : 文件描述
 */
public class InvoiceOrderStatusChangeRequest {
    /**
     * mallid
     */
    @JsonProperty("MallId")
    private long MallId;

    /**
     * 发票订单ID
     */
    @JsonProperty("OrderId")
    private long OrderId;

    /**
     * 发票中心订单号
     */
    @JsonProperty("OrderNo")
    private String OrderNo;

    /**
     * 开票业务单号
     */
    @JsonProperty("BusinessOrderNo")
    private String BusinessOrderNo;

    /**
     * 开票状态 1：预下单成功，-1：预下单超时，-4：申请失败，
     * 2：开票中，-2：开票超时，3：开票成功，-3:开票失败
     */
    @JsonProperty("InvoiceStatus")
    private Integer InvoiceStatus;


    /**
     * 操作时间
     */
    @JsonProperty("OpTime")
    private String OpTime;

    public long getMallId() {
        return MallId;
    }

    public void setMallId(long mallId) {
        MallId = mallId;
    }

    public long getOrderId() {
        return OrderId;
    }

    public void setOrderId(long orderId) {
        OrderId = orderId;
    }

    public String getOrderNo() {
        return OrderNo;
    }

    public void setOrderNo(String orderNo) {
        OrderNo = orderNo;
    }

    public String getBusinessOrderNo() {
        return BusinessOrderNo;
    }

    public void setBusinessOrderNo(String businessOrderNo) {
        BusinessOrderNo = businessOrderNo;
    }

    public Integer getInvoiceStatus() {
        return InvoiceStatus;
    }

    public void setInvoiceStatus(Integer invoiceStatus) {
        InvoiceStatus = invoiceStatus;
    }

    public String getOpTime() {
        return OpTime;
    }

    public void setOpTime(String opTime) {
        OpTime = opTime;
    }
}
