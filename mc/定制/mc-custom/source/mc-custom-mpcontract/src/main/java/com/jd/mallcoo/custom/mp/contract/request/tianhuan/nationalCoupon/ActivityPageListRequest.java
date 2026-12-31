package com.jd.mallcoo.custom.mp.contract.request.tianhuan.nationalCoupon;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2025-08-05
 */
public class ActivityPageListRequest extends BasePageRequest {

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

    /**
     * 状态
     */
    @JsonProperty(value = "Status")
    private Integer status;

    /**
     * 关键字
     */
    @JsonProperty(value = "KeyWord")
    private String keyWord;

    /**
     *适用等级
     */
    @JsonProperty(value = "CardTypeId")
    private Long cardTypeId;
    /**
     * 支付方式
     */
    @JsonProperty(value = "PaymentMethod")
    private Integer paymentMethod;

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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getKeyWord() {
        return keyWord;
    }

    public void setKeyWord(String keyWord) {
        this.keyWord = keyWord;
    }

    public Long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(Long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public Integer getPaymentMethod() {
        return paymentMethod;
    }

    public void setPaymentMethod(Integer paymentMethod) {
        this.paymentMethod = paymentMethod;
    }
}
