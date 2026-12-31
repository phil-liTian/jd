package com.jd.mallcoo.custom.mp.contract.response.xingheCZK;

import com.alibaba.excel.annotation.ExcelIgnore;
import com.alibaba.excel.annotation.ExcelProperty;
import com.alibaba.excel.annotation.format.DateTimeFormat;
import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class ShoppingCardRefundOrderResponse {

    @ApiModelProperty(value = "ID")
    @ExcelIgnore
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    @ApiModelProperty(value = "提货卡订单编号")
    @ExcelProperty(index = 0, value = "订单编号")
    private String orderNo;

    @ApiModelProperty(value = "提货卡卡号")
    @ExcelProperty(index = 1, value = "提货卡卡号")
    private String storeCardNo;

    @ApiModelProperty(value = "退款单号")
    @ExcelProperty(index = 2, value = "退款单号")
    private String refundOrderNo;

    @ApiModelProperty(value = "退款单号")
    @ExcelIgnore
    private String refundOrderID;

    @ApiModelProperty(value = "UserID")
    @ExcelIgnore
    private long userID;

    @ApiModelProperty(value = "会员手机号")
    @ExcelProperty(index = 3, value = "会员手机号")
    private String mobile;
    
    @ApiModelProperty(value = "购买卡面额")
    @ExcelProperty(index = 4, value = "购买卡面额")
    private Double displayAmount;

    @ApiModelProperty(value = "退款金额")
    @ExcelProperty(index = 5, value = "退款金额")
    private Double refundAmount;

    @ApiModelProperty(value = "实付金额")
    @ExcelProperty(index = 6, value = "实付金额")
    private Double payAmount;

    @ApiModelProperty(value = "退款时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ExcelIgnore
    @DateTimeFormat("yyyy-MM-dd HH:mm:ss")
    private LocalDateTime refundTime;

    @ExcelProperty(index = 7, value = "退款时间")
    private String refundTimeStr;

    /**
     * 退款状态
     * 2 退款中
     * 1 退款成功
     * 3 退款失败
     */
    @ApiModelProperty(value = "退款状态")
    @ExcelIgnore
    private Integer refundStatus;

    @ApiModelProperty(value = "退款状态")
    @ExcelProperty(index = 8, value = "退款状态")
    private String refundStatusStr;


    /**
     * 记录更新时间
     */
    @ApiModelProperty("记录更新时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    @ExcelIgnore
    private LocalDateTime updateTime;

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
        if(this.refundStatus == 1){
            if(updateTime != null){
                this.refundSuccessTimeStr = DateTimeUtil.getLocalDateTimeToStr(updateTime,"");
            }
            this.refundSuccessTime = this.updateTime;
        }
    }

    @ApiModelProperty(value = "退款到账时间")
    @ExcelIgnore
    @DateTimeFormat("yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime refundSuccessTime;

    @ApiModelProperty(value = "退款到账时间")
    @ExcelProperty(index = 9, value = "退款到账时间")
    private String refundSuccessTimeStr;


    /**
     * 提货卡类型
     * 0：主卡充值
     * 1：COCO提货卡
     * 2：品类提货卡
     */
    @ApiModelProperty(value = "订单类型")
    @ExcelIgnore
    private Integer cardType;

    @ApiModelProperty(value = "订单类型")
    @ExcelProperty(index = 10, value = "订单类型")
    private String cardTypeStr;


    public String getRefundTimeStr() {
        return refundTimeStr;
    }

    public void setRefundTimeStr(String refundTimeStr) {
        this.refundTimeStr = refundTimeStr;
    }

    public String getRefundSuccessTimeStr() {
        return refundSuccessTimeStr;
    }

    public void setRefundSuccessTimeStr(String refundSuccessTimeStr) {
        this.refundSuccessTimeStr = refundSuccessTimeStr;
    }

    public LocalDateTime getRefundSuccessTime() {
        return refundSuccessTime;
    }

    public void setRefundSuccessTime(LocalDateTime refundSuccessTime) {

        if(refundSuccessTime != null){
            this.refundSuccessTimeStr = DateTimeUtil.getLocalDateTimeToStr(refundSuccessTime,"");
        }

        this.refundSuccessTime = refundSuccessTime;
    }

    /**
     * 退款审核状态
     */
    @ExcelIgnore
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
        if(refundTime != null){
            this.refundTimeStr = DateTimeUtil.getLocalDateTimeToStr(refundTime,"");
        }
        this.refundTime = refundTime;
    }

    public Integer getRefundStatus() {
        return refundStatus;
    }

    public void setRefundStatus(Integer refundStatus) {
        String refundStatusStr = "";
        if(refundStatus != null){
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

    public Integer getCardType() {
        return cardType;
    }

    public void setCardType(Integer cardType) {
        String cardTypeStr = "";
        if(cardType != null){
            switch(cardType){
                case 0:
                    cardTypeStr ="充值订单";
                    break;
                case 1:
                    cardTypeStr = "通用卡订单";
                    break;
                case 2:
                    cardTypeStr = "品类卡订单";
                    break;
            }
        }
        this.cardTypeStr = cardTypeStr;
        this.cardType = cardType;
    }

    public String getCardTypeStr() {
        return cardTypeStr;
    }

    public void setCardTypeStr(String cardTypeStr) {
        this.cardTypeStr = cardTypeStr;
    }
}
