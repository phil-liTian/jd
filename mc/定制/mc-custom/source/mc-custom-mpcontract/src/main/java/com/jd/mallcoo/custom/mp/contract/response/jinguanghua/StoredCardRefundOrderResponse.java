package com.jd.mallcoo.custom.mp.contract.response.jinguanghua;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class StoredCardRefundOrderResponse {

    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    @ApiModelProperty(value = "储值卡订单编号")
    @ExcelAttribute(order = 1, headerName = "订单编号")
    private String orderNo;

    @ApiModelProperty(value = "储值卡卡号")
    @ExcelAttribute(order = 2, headerName = "储值卡卡号")
    private String storeCardNo;

    @ApiModelProperty(value = "退款单号")
    @ExcelAttribute(order = 3, headerName = "退款单号")
    private String refundOrderNo;

    @ApiModelProperty(value = "退款单号")
    private String refundOrderID;

    @ApiModelProperty(value = "UserID")
    private long userID;

    @ApiModelProperty(value = "会员手机号")
    @ExcelAttribute(order = 4, headerName = "会员手机号")
    private String mobile;
    
    @ApiModelProperty(value = "购买卡面额")
    @ExcelAttribute(order = 5, headerName = "购买卡面额")
    private Double displayAmount;

    @ApiModelProperty(value = "退款金额")
    @ExcelAttribute(order = 6, headerName = "退款金额")
    private Double refundAmount;

    @ApiModelProperty(value = "实付金额")
    @ExcelAttribute(order = 7, headerName = "实付金额")
    private Double payAmount;

    @ApiModelProperty(value = "退款时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ExcelAttribute(order = 8, headerName = "退款时间", dateTimeFormatString = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime refundTime;

    /**
     * 退款状态
     * 2 退款中
     * 1 退款成功
     * 3 退款失败
     */
    @ApiModelProperty(value = "退款状态")
    private Integer refundStatus;

    @ApiModelProperty(value = "退款状态")
    @ExcelAttribute(order = 9, headerName = "退款状态")
    private String refundStatusStr;


    /**
     * 记录更新时间
     */
    @ApiModelProperty("记录更新时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime updateTime;

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
        if(this.refundStatus == 1){
            this.refundSuccessTime = this.updateTime;
        }
    }

    @ApiModelProperty(value = "退款到账时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ExcelAttribute(order = 10, headerName = "退款到账时间", dateTimeFormatString = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime refundSuccessTime;

    public LocalDateTime getRefundSuccessTime() {
        return refundSuccessTime;
    }

    public void setRefundSuccessTime(LocalDateTime refundSuccessTime) {
        this.refundSuccessTime = refundSuccessTime;
    }

    /**
     * 退款审核状态
     */
    private Integer refundAuditStatus;

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getStoreCardNo() {
        return storeCardNo;
    }

    public void setStoreCardNo(String storeCardNo) {
        this.storeCardNo = storeCardNo;
    }

    public String getRefundOrderNo() {
        return refundOrderNo;
    }

    public void setRefundOrderNo(String refundOrderNo) {
        this.refundOrderNo = refundOrderNo;
    }

    public String getRefundOrderID() {
        return refundOrderID;
    }

    public void setRefundOrderID(String refundOrderID) {
        this.refundOrderID = refundOrderID;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Double getDisplayAmount() {
        return displayAmount;
    }

    public void setDisplayAmount(Double displayAmount) {
        this.displayAmount = displayAmount;
    }

    public Double getRefundAmount() {
        return refundAmount;
    }

    public void setRefundAmount(Double refundAmount) {
        this.payAmount = refundAmount;
        this.refundAmount = refundAmount;
    }

    public LocalDateTime getRefundTime() {
        return refundTime;
    }

    public void setRefundTime(LocalDateTime refundTime) {
        this.refundTime = refundTime;
    }

    public Integer getRefundStatus() {
        return refundStatus;
    }

    public void setRefundStatus(Integer refundStatus) {
        String refundStatusStr = "";
        switch(refundStatus){
            case 1:
                refundStatusStr ="退款成功";
                break;
            case 2:
                refundStatusStr = "退款中";
                break;
            case 3:
                refundStatusStr = "退款失败";
                break;
            case 4:
                refundStatusStr = "退卡成功";
                break;
        }
        this.refundStatusStr = refundStatusStr;
        this.refundStatus = refundStatus;
    }

    public String getRefundStatusStr() {
        return refundStatusStr;
    }

    public void setRefundStatusStr(String refundStatusStr) {
        this.refundStatusStr = refundStatusStr;
    }

    public Integer getRefundAuditStatus() {
        return refundAuditStatus;
    }

    public void setRefundAuditStatus(Integer refundAuditStatus) {
        this.refundAuditStatus = refundAuditStatus;
    }

    public Double getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(Double payAmount) {
        this.payAmount = payAmount;
    }
}
