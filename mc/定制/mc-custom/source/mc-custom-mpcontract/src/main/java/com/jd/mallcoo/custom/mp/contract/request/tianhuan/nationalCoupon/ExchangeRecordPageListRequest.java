package com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025/8/29
 */
public class ExchangeRecordPageListRequest extends BasePageRequest {

    /**
     * 关键字
     */
    @JsonProperty(value = "ActivityId")
    private  Long  activityId;


    /**
     * 关键字
     */
    @JsonProperty(value = "CategoryId")
    private  Long  categoryId;
    /**
     * 关键字
     */
    @JsonProperty(value = "Keyword")
    private  String  keyword;

    /**
     * 状态
     */
    @JsonProperty(value = "Status")
    private  Integer status;

    /**
     * 扣积分状态
     */
    @JsonProperty(value = "BonusStatus")
    private  Integer bonusStatus;
    /**
     * 发券状态
     */
    @JsonProperty(value = "SendCouponStatus")
    private  Integer sendCouponStatus;

    /**
     * 支付方式
     */
    @JsonProperty(value = "PaymentMethod")
    private Integer paymentMethod;

    /**
     * 起始操作时间
     */
    @ApiModelProperty(value = "起始操作时间",name ="TimeStart" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty(value = "TimeStart")
    private LocalDateTime timeStart;

    /**
     * 截止操作时间
     */
    @ApiModelProperty(value = "截止操作时间",name ="TimeEnd" )
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonProperty(value = "TimeEnd")
    private LocalDateTime timeEnd;

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
    }

    public String getKeyword() {
        return keyword;
    }

    public void setKeyword(String keyword) {
        this.keyword = keyword;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getBonusStatus() {
        return bonusStatus;
    }

    public void setBonusStatus(Integer bonusStatus) {
        this.bonusStatus = bonusStatus;
    }

    public Integer getSendCouponStatus() {
        return sendCouponStatus;
    }

    public void setSendCouponStatus(Integer sendCouponStatus) {
        this.sendCouponStatus = sendCouponStatus;
    }

    public Integer getPaymentMethod() {
        return paymentMethod;
    }

    public void setPaymentMethod(Integer paymentMethod) {
        this.paymentMethod = paymentMethod;
    }

    public LocalDateTime getTimeStart() {
        return timeStart;
    }

    public void setTimeStart(LocalDateTime timeStart) {
        this.timeStart = timeStart;
    }

    public LocalDateTime getTimeEnd() {
        return timeEnd;
    }

    public void setTimeEnd(LocalDateTime timeEnd) {
        this.timeEnd = timeEnd;
    }
}
