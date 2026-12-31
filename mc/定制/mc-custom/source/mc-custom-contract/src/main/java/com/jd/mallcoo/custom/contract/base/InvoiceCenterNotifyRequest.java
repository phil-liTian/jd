package com.jd.mallcoo.custom.contract.base;

import com.fasterxml.jackson.annotation.JsonProperty;

public class InvoiceCenterNotifyRequest extends BaseMallIDRequest{

    /**
     * 发票订单ID
     */
    @JsonProperty("OrderId")
    private long orderId;

    /**
     * 发票中心订单号
     */
    @JsonProperty("OrderNo")
    private String orderNo;

    /**
     * 开票业务单号
     */
    @JsonProperty("BusinessOrderNo")
    private String businessOrderNo;

    /**
     * 开票状态 1：预下单成功，-1：预下单超时，-4：申请失败，2：开票中，-2：开票超时，3：开票成功，-3:开票失败
     */
    @JsonProperty("InvoiceStatus")
    private Integer invoiceStatus;

    private String invoiceStatusStr;

    /**
     * 操作时间
     */
    @JsonProperty("OpTime")
    private String opTime;

    /**
     * 订单日志事件
     */
    @JsonProperty("LogEvent")
    private Integer logEvent;


    public long getOrderId() {
        return orderId;
    }

    public void setOrderId(long orderId) {
        this.orderId = orderId;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getBusinessOrderNo() {
        return businessOrderNo;
    }

    public void setBusinessOrderNo(String businessOrderNo) {
        this.businessOrderNo = businessOrderNo;
    }

    public Integer getInvoiceStatus() {
        return invoiceStatus;
    }

    public void setInvoiceStatus(Integer invoiceStatus) {
        String statusStr = "";
        if(invoiceStatus != null){
//          * 开票状态 1：预下单成功，-1：预下单超时，-4：申请失败，2：开票中，-2：开票超时，3：开票成功，-3:开票失败
            switch (invoiceStatus) {
                case -4:
                    statusStr = "申请失败";
                    break;
                case -3:
                    statusStr = "开票失败";
                    break;
                case -2:
                    statusStr = "开票超时";
                    break;
                case -1:
                    statusStr = "预下单超时";
                    break;
                case 1:
                    statusStr = "预下单成功";
                    break;
                case 2:
                    statusStr = "开票中";
                    break;
                case 3:
                    statusStr = "开票成功";
                    break;
                default:
                    break;
            }
        }
        this.invoiceStatusStr = statusStr;
        this.invoiceStatus = invoiceStatus;
    }

    public String getOpTime() {
        return opTime;
    }

    public void setOpTime(String opTime) {
        this.opTime = opTime;
    }

    public void setLogEvent(Integer logEvent) {
        this.logEvent = logEvent;
    }

    public Integer getLogEvent()
    {
        if(this.invoiceStatus>0)
            return this.invoiceStatus;
        else if(this.invoiceStatus == -1)
            return 5;
        else if(this.invoiceStatus == -2)
            return 9;
        else
            return 8;
    }

    public String getInvoiceStatusStr() {
        return invoiceStatusStr;
    }

    public void setInvoiceStatusStr(String invoiceStatusStr) {
        this.invoiceStatusStr = invoiceStatusStr;
    }
}
