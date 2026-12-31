package com.jd.mallcoo.custom.mp.contract.response.receipt;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;

public class ReceiptMarketingResultByEnterIDResponse {

    /**
     *交易ID
     */

    @ApiModelProperty(value = "营销ID")
    private String enterId;

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "营销时间")
    private LocalDateTime createTime;

    @ApiModelProperty(value = "小票张数")
    private Integer receiptNumber;

    @ApiModelProperty(value = "消费总额")
    private BigDecimal consumptionAmount;

    @ApiModelProperty(value = "营销总额")
    private BigDecimal marketingAmount;

    /**
     *状态
     * 1：营销成功
     * 2：营销失败
     * 3：累计中
     * 4：未返回
     * 0：保存失败
     */
    private Integer status;

    /**
     *内容
     */
    private String message;

    /**
     *计划id
     */
    private long planID;


    public String getEnterId() {
        return enterId;
    }

    public void setEnterId(String enterId) {
        this.enterId = enterId;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public Integer getReceiptNumber() {
        return receiptNumber;
    }

    public void setReceiptNumber(Integer receiptNumber) {
        this.receiptNumber = receiptNumber;
    }

    public BigDecimal getConsumptionAmount() {
        return consumptionAmount;
    }

    public void setConsumptionAmount(BigDecimal consumptionAmount) {
        this.consumptionAmount = consumptionAmount;
    }

    public BigDecimal getMarketingAmount() {
        return marketingAmount;
    }

    public void setMarketingAmount(BigDecimal marketingAmount) {
        this.marketingAmount = marketingAmount;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public long getPlanID() {
        return planID;
    }

    public void setPlanID(long planID) {
        this.planID = planID;
    }
}
