package com.jd.mallcoo.invoicecenter.mp.contract.request;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.invoicecenter.mp.contract.base.BasePageRequest;

import java.time.LocalDateTime;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 17:01
 * @desc : 分页获取订单数据
 */
public class InvoiceOrderPageRequest extends BasePageRequest {
    /**
     * 商场id
     */
    @JsonProperty("MallID")
    private Long mallId;

    /**
     * 开始时间
     */
    @JsonProperty(value = "StartTime")
    @JsonFormat(shape = JsonFormat.Shape.STRING ,pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;

    /**
     * 开始时间
     */
    @JsonProperty(value = "EndTime")
    @JsonFormat(shape = JsonFormat.Shape.STRING,pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;

    /**
     * 发票中心订单号
     */
    @JsonProperty(value = "InvoiceOrderNo")
    private String invoiceOrderNo;


    /**
     * 业务单号
     */
    @JsonProperty(value = "BusinessOrderNo")
    private String businessOrderNo;

    /**
     * 开票业务
     */
    @JsonProperty(value = "BusinessType")
    private Integer businessType;

    /**
     * 开票抬头
     */
    @JsonProperty(value = "Buyer")
    private String buyer ;

    /**
     * 开票税号
     */
    @JsonProperty(value = "RatNo")
    private String ratNo ;

    /**
     * 开票状态
     */
    @JsonProperty(value = "InvoiceStatus")
    private Integer invoiceStatus;

    /**
     * 业务方订单号
     */
    @JsonProperty(value = "OrderNo")
    private String orderNo;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public String getInvoiceOrderNo() {
        return invoiceOrderNo;
    }

    public void setInvoiceOrderNo(String invoiceOrderNo) {
        this.invoiceOrderNo = invoiceOrderNo;
    }

    public String getBusinessOrderNo() {
        return businessOrderNo;
    }

    public void setBusinessOrderNo(String businessOrderNo) {
        this.businessOrderNo = businessOrderNo;
    }

    public Integer getBusinessType() {
        return businessType;
    }

    public void setBusinessType(Integer businessType) {
        this.businessType = businessType;
    }

    public String getBuyer() {
        return buyer;
    }

    public void setBuyer(String buyer) {
        this.buyer = buyer;
    }

    public String getRatNo() {
        return ratNo;
    }

    public void setRatNo(String ratNo) {
        this.ratNo = ratNo;
    }

    public Integer getInvoiceStatus() {
        return invoiceStatus;
    }

    public void setInvoiceStatus(Integer invoiceStatus) {
        this.invoiceStatus = invoiceStatus;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }
}
