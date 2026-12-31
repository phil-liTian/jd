package com.jd.mallcoo.custom.contract.dto.yidigang;

import java.math.BigDecimal;
import java.time.LocalDateTime;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.contract.base.BaseDto;

public class OrderResponse extends BaseDto {
    private String orderNum;
    private Integer payStatus;
    private Long duration;
    private LocalDateTime effectTime;
    private LocalDateTime invalidTime;
    private BigDecimal totalAmount;
    private String carNumOne;
    private String carNumTwo;
    private Long priceType;
    private String priceTypeName;
    private LocalDateTime payTime;
    private BigDecimal price;
    
    private String invoiceNo;
    /**
     * 1:预下单成功
     * -1：预下单超时
     * -4：申请失败
     * 2：开票中
     * 3：开票成功
     * -3：开票失败
     */
    private Integer invaiceStatus;

    /**
     * 单位
     * 0：天
     * 1：月
     * 2：固定日期
     */
    private Integer unit;

    private String agreementManager;
    private String buildName;

    public String getPriceTypeName() {
        return priceTypeName;
    }

    public void setPriceTypeName(String priceTypeName) {
        this.priceTypeName = priceTypeName;
    }

    public String getAgreementManager() {
        return agreementManager;
    }

    public void setAgreementManager(String agreementManager) {
        this.agreementManager = agreementManager;
    }

    public String getBuildName() {
        return buildName;
    }

    public void setBuildName(String buildName) {
        this.buildName = buildName;
    }

    public Integer getUnit() {
        return unit;
    }

    public void setUnit(Integer unit) {
        this.unit = unit;
        if(unit==null){
            this.unit=1;
        }
    }

    public String getInvoiceNo() {
        return invoiceNo;
    }

    public void setInvoiceNo(String invoiceNo) {
        this.invoiceNo = invoiceNo;
    }

    public Integer getInvaiceStatus() {
        return invaiceStatus;
    }

    public void setInvaiceStatus(Integer invaiceStatus) {
        this.invaiceStatus = invaiceStatus;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
    }



    public Long getPriceType() {
        return priceType;
    }

    public void setPriceType(Long priceType) {
        this.priceType = priceType;
    }
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime getPayTime() {
        return payTime;
    }

    public void setPayTime(LocalDateTime payTime) {
        this.payTime = payTime;
    }

    public String getOrderNum() {
        return orderNum;
    }

    public void setOrderNum(String orderNum) {
        this.orderNum = orderNum;
    }

    public Integer getPayStatus() {
        return payStatus;
    }

    public String getTxtPayStatus(){
        switch(payStatus){
            case 0:
            return "待支付";
            case 1:
            return "超时取消";
            case 2:
            return "缴费失败";
            case 3:
            return "缴费成功";
        }
        return null;
    }
    public void setPayStatus(Integer payStatus) {
        this.payStatus = payStatus;
    }

    public Long getDuration() {
        return duration;
    }

    public void setDuration(Long duration) {
        this.duration = duration;
    }

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime getEffectTime() {
        return effectTime;
    }

    public void setEffectTime(LocalDateTime effectTime) {
        this.effectTime = effectTime;
    }

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime getInvalidTime() {
        return invalidTime;
    }

    public void setInvalidTime(LocalDateTime invalidTime) {
        this.invalidTime = invalidTime;
    }

    public BigDecimal getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(BigDecimal totalAmount) {
        this.totalAmount = totalAmount;
    }

    public String getCarNumOne() {
        return carNumOne;
    }

    public void setCarNumOne(String carNumOne) {
        this.carNumOne = carNumOne;
    }

    public String getCarNumTwo() {
        return carNumTwo;
    }

    public void setCarNumTwo(String carNumTwo) {
        this.carNumTwo = carNumTwo;
    }

}
